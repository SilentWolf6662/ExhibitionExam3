using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;
using System.Globalization;
using System.Reflection;
using System.Text.Json;

namespace QuizService.InfrastructureLib.Repositories;

/// <summary>
/// Midlertidig Redis-implementering af IPlayerRepository.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisPlayerRepositoryImpl(IConnectionMultiplexer redis) : IPlayerRepository
{
    private readonly IDatabase _db = redis.GetDatabase();

    // Så længe gemmes en spiller efter seneste svar ("Prøv igen" virker inden for den tid)
    private static readonly TimeSpan PlayerLifetime = TimeSpan.FromDays(1);

    public async Task AddAsync(Player player)
    {
        // Transaktion, så hash og id-set altid gemmes sammen
        var transaction = _db.CreateTransaction();

        _ = transaction.HashSetAsync(RedisKeys.Player(player.Id), ToHash(player));
        // Spillere ryddes selv op efter et døgn, så kiosken ikke samler tusindvis af gamle spillere.
        // Highscoren ligger i Core og påvirkes ikke
        _ = transaction.KeyExpireAsync(RedisKeys.Player(player.Id), PlayerLifetime);
        _ = transaction.SetAddAsync(RedisKeys.PlayerIds, player.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Spilleren kunne ikke gemmes i Redis");
    }

    public async Task<Player?> GetByIdAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.Player(id));
        if (hash.Length == 0)
            return null;

        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        return Restore(id, fields);
    }

    public async Task DeleteAsync(Player player)
    {
        // Transaktion, så hash og id i set altid fjernes sammen
        var transaction = _db.CreateTransaction();

        _ = transaction.KeyDeleteAsync(RedisKeys.Player(player.Id));
        _ = transaction.SetRemoveAsync(RedisKeys.PlayerIds, player.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Spilleren kunne ikke slettes i Redis");
    }

    // Hele hashen overskrives, så nye svar og ændret status kommer med.
    // Gemmes kun hvis spilleren ikke er gemt imellem (se RedisVersion). Fx hvis en gæst trykker to gange,
    // så begge svar ellers bliver godkendt og talt med i CorrectAnswers
    public async Task UpdateAsync(Player player)
    {
        var key = RedisKeys.Player(player.Id);
        var transaction = _db.CreateTransaction();
        RedisVersion.AddConditions(transaction, key, player.Version);

        _ = transaction.HashSetAsync(key, ToHash(player));
        _ = transaction.HashSetAsync(key, RedisVersion.Field, player.Version + 1);
        _ = transaction.KeyExpireAsync(key, PlayerLifetime); // Et døgn fra seneste svar

        if (!await transaction.ExecuteAsync())
            throw new ConcurrencyException("Spilleren er ændret eller slettet imens. Hent den igen og prøv igen");
    }

    private static HashEntry[] ToHash(Player player) =>
    [
        new HashEntry(RedisKeys.PlayerFields.Id, player.Id.ToString()),
        new HashEntry(RedisKeys.PlayerFields.QuizId, player.QuizId.ToString()),
        new HashEntry(RedisKeys.PlayerFields.TotalQuestions, player.TotalQuestions),
        new HashEntry(RedisKeys.PlayerFields.CorrectAnswers, player.CorrectAnswers),
        new HashEntry(RedisKeys.PlayerFields.IsPreview, player.IsPreview ? 1 : 0),
        new HashEntry(RedisKeys.PlayerFields.StartedAt, player.StartedAt.ToString("O")),
        new HashEntry(RedisKeys.PlayerFields.FinishedAt, player.FinishedAt?.ToString("O") ?? ""), // Tom = ikke færdig
        new HashEntry(RedisKeys.PlayerFields.Answers, JsonSerializer.Serialize(
            player.Answers.Select(a => new RedisKeys.StoredPlayerAnswer(a.QuestionId, a.AnswerOptionId, a.IsCorrect, a.AnsweredAt))))
    ];

    // Genskaber en gemt spiller på samme måde som EF Core gør: via private constructors og private setters
    private static Player Restore(Guid id, Dictionary<string, string> fields)
    {
        var player = (Player)Activator.CreateInstance(typeof(Player), nonPublic: true)!;
        SetProperty(player, nameof(Player.Id), id);
        SetProperty(player, nameof(Player.QuizId), Guid.Parse(fields[RedisKeys.PlayerFields.QuizId]));
        SetProperty(player, nameof(Player.Version), RedisVersion.Read(fields));

        // Ældre spillere i Redis har ikke felterne endnu
        if (fields.TryGetValue(RedisKeys.PlayerFields.TotalQuestions, out var total))
            SetProperty(player, nameof(Player.TotalQuestions), int.Parse(total));

        if (fields.TryGetValue(RedisKeys.PlayerFields.CorrectAnswers, out var correct))
            SetProperty(player, nameof(Player.CorrectAnswers), int.Parse(correct));

        if (fields.TryGetValue(RedisKeys.PlayerFields.IsPreview, out var preview))
            SetProperty(player, nameof(Player.IsPreview), preview == "1");

        if (fields.TryGetValue(RedisKeys.PlayerFields.StartedAt, out var started))
            SetProperty(player, nameof(Player.StartedAt), DateTime.Parse(started, null, DateTimeStyles.RoundtripKind));

        if (fields.TryGetValue(RedisKeys.PlayerFields.FinishedAt, out var finished) && finished != "")
            SetProperty(player, nameof(Player.FinishedAt), DateTime.Parse(finished, null, DateTimeStyles.RoundtripKind));

        // Svarene lægges direkte i den private liste via den internal constructor
        var answers = (List<PlayerAnswer>)typeof(Player)
            .GetField("_answers", BindingFlags.NonPublic | BindingFlags.Instance)!
            .GetValue(player)!;

        var stored = fields.TryGetValue(RedisKeys.PlayerFields.Answers, out var json)
            ? JsonSerializer.Deserialize<List<RedisKeys.StoredPlayerAnswer>>(json) ?? []
            : [];

        foreach (var s in stored)
        {
            var answer = (PlayerAnswer)Activator.CreateInstance(
                typeof(PlayerAnswer), BindingFlags.NonPublic | BindingFlags.Instance, null,
                [s.QuestionId, s.AnswerOptionId, s.IsCorrect], null)!;

            // Constructoren sætter AnsweredAt til nu, så det gemte tidspunkt sættes bagefter
            SetProperty(answer, nameof(PlayerAnswer.AnsweredAt), s.AnsweredAt);
            answers.Add(answer);
        }

        return player;
    }

    private static void SetProperty(object target, string name, object value) =>
        target.GetType().GetProperty(name)!.SetValue(target, value);
}
