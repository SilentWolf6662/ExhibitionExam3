using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.InfrastructureLib.Repositories;

/// <summary>
/// Midlertidig Redis-implementering af IQuizRepository.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisQuizRepositoryImpl(IConnectionMultiplexer redis) : IQuizRepository
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task AddAsync(Quiz quiz)
    {
        // Transaktion, så hash og id-set altid gemmes sammen
        var transaction = _db.CreateTransaction();

        _ = transaction.HashSetAsync(RedisKeys.Quiz(quiz.Id), ToHash(quiz));
        _ = transaction.SetAddAsync(RedisKeys.QuizIds, quiz.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Quizzen kunne ikke gemmes i Redis");
    }

    public async Task<Quiz?> GetByIdAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.Quiz(id));
        if (hash.Length == 0)
            return null;

        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        return Restore(
            id,
            fields[RedisKeys.QuizFields.Title]);
    }

    public async Task UpdateAsync(Quiz quiz) =>
        await _db.HashSetAsync(RedisKeys.Quiz(quiz.Id), ToHash(quiz));

    public async Task DeleteAsync(Quiz quiz)
    {
        // Transaktion, så hash og id i set altid fjernes sammen
        var transaction = _db.CreateTransaction();

        _ = transaction.KeyDeleteAsync(RedisKeys.Quiz(quiz.Id));
        _ = transaction.SetRemoveAsync(RedisKeys.QuizIds, quiz.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Quizzen kunne ikke slettes i Redis");
    }

    private static HashEntry[] ToHash(Quiz quiz) =>
    [
        new HashEntry(RedisKeys.QuizFields.Id, quiz.Id.ToString()),
        new HashEntry(RedisKeys.QuizFields.Title, quiz.Title),
    ];

    // Genskaber en gemt Quiz på samme måde som EF Core gør:
    // via den private constructor og private setter på Id, så domænet ikke skal ændres for Redis' skyld
    private static Quiz Restore(Guid id, string title)
    {
        var quiz = (Quiz)Activator.CreateInstance(typeof(Quiz), nonPublic: true)!;
        typeof(Quiz).GetProperty(nameof(Quiz.Id))!.SetValue(quiz, id);
        quiz.Update(title);

        return quiz;
    }
}
