using QuizService.FacadeLib.Queries.DTOs;
using QuizService.FacadeLib.Queries.Interfaces;
using QuizService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.InfrastructureLib.QueryHandlers;
/// <summary>
/// Midlertidig Redis-implementering af IAnswerOptionQueries.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisAnswerOptionQueryHandlerImpl(IConnectionMultiplexer redis) : IAnswerOptionQueries
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task<IReadOnlyList<AnswerOptionDto>> GetAllAsync()
    {
        var ids = await _db.SetMembersAsync(RedisKeys.AnswerOptionIds);
        if (ids.Length == 0)
            return [];

        // Henter alle hashes i én omgang (pipelining) i stedet for én request ad gangen
        var tasks = ids
            .Select(id => _db.HashGetAllAsync(RedisKeys.AnswerOption(Guid.Parse(id.ToString()))))
            .ToArray();
        var hashes = await Task.WhenAll(tasks);

        return hashes
            .Where(h => h.Length > 0)
            .Select(ToDto)
            .ToList();
    }

    public async Task<AnswerOptionDto?> GetAnswerOptionByIdAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.AnswerOption(id));

        return hash.Length == 0 ? null : ToDto(hash);
    }

    private static AnswerOptionDto ToDto(HashEntry[] hash)
    {
        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        return new AnswerOptionDto(
            Guid.Parse(fields[RedisKeys.AnswerOptionFields.Id]),
            fields[RedisKeys.AnswerOptionFields.Context]);
    }
}
