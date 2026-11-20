using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace QuizService.InfrastructureLib.Repositories;

/// <summary>
/// Midlertidig Redis-implementering af IAnswerOptionRepository.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisAnswerOptionRepositoryImpl(IConnectionMultiplexer redis) : IAnswerOptionRepository
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task AddAsync(AnswerOption answerOption)
    {
        // Transaktion, så hash og id-set altid gemmes sammen
        var transaction = _db.CreateTransaction();

        _ = transaction.HashSetAsync(RedisKeys.AnswerOption(answerOption.Id), ToHash(answerOption));
        _ = transaction.SetAddAsync(RedisKeys.AnswerOptionIds, answerOption.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Svarmuligheden kunne ikke gemmes i Redis");
    }

    public async Task<AnswerOption?> GetByIdAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.AnswerOption(id));
        if (hash.Length == 0)
            return null;

        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        return Restore(
            id,
            fields[RedisKeys.AnswerOptionFields.Context]);
    }

    // Hele hashen overskrives, så nye svarmuligheder og nyt rigtigt svar kommer med
    public async Task UpdateAsync(AnswerOption answerOption) =>
        await _db.HashSetAsync(RedisKeys.AnswerOption(answerOption.Id), ToHash(answerOption));

    public async Task DeleteAsync(AnswerOption answerOption)
    {
        // Transaktion, så hash og id i set altid fjernes sammen
        var transaction = _db.CreateTransaction();

        _ = transaction.KeyDeleteAsync(RedisKeys.AnswerOption(answerOption.Id));
        _ = transaction.SetRemoveAsync(RedisKeys.AnswerOptionIds, answerOption.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Svarmulighed kunne ikke slettes i Redis");
    }

    private static HashEntry[] ToHash(AnswerOption answerOption) =>
    [
        new HashEntry(RedisKeys.AnswerOptionFields.Id, answerOption.Id.ToString()),
        new HashEntry(RedisKeys.AnswerOptionFields.Context, answerOption.Context)
    ];

    // Genskaber et gemt spørgsmål på samme måde som EF Core gør: via private constructors og private setters.
    // AnswerOption.Update kan ikke bruges her, da den laver nye svarmuligheder med nye Id'er,

    private static AnswerOption Restore(Guid id, string context)
    {
        var answerOption = (AnswerOption)Activator.CreateInstance(typeof(AnswerOption), nonPublic: true)!;
        SetProperty(answerOption, nameof(AnswerOption.Id), id);
        SetProperty(answerOption, nameof(AnswerOption.Context), context);

        return answerOption;
    }

    private static void SetProperty(object target, string name, object value) =>
        target.GetType().GetProperty(name)!.SetValue(target, value);
}
