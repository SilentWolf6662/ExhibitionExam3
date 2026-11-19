using QuizService.FacadeLib.Queries.DTOs;
using QuizService.FacadeLib.Queries.Interfaces;
using QuizService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.InfrastructureLib.QueryHandlers;

/// <summary>
/// Midlertidig Redis-implementering af IQuizQueries.
/// Erstattes af en EF Core-version (MariaDB/MySQL) ved kun at skifte registreringen i InfrastructureDI.
/// </summary>

public class RedisQuizQueryHandlerImpl(IConnectionMultiplexer redis) : IQuizQueries
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task<IReadOnlyList<QuizDto>> GetAllAsync()
    {
        var ids = await _db.SetMembersAsync(RedisKeys.QuizIds);
        if (ids.Length == 0)
            return [];

        // Henter alle hashes i én omgang (pipelining) i stedet for én request ad gangen
        var tasks = ids
            .Select(id => _db.HashGetAllAsync(RedisKeys.Quiz(Guid.Parse(id.ToString()))))
            .ToArray();
        var hashes = await Task.WhenAll(tasks);

        return hashes
            .Where(h => h.Length > 0)
            .Select(ToDto)
            .ToList();
    }

    public async Task<QuizDto?> GetQuizByIdAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.Quiz(id));

        return hash.Length == 0 ? null : ToDto(hash);
    }

    private static QuizDto ToDto(HashEntry[] hash)
    {
        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        return new QuizDto(
            Guid.Parse(fields[RedisKeys.QuizFields.Id]),
            fields[RedisKeys.QuizFields.Title]);
    }
}