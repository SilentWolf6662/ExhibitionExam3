using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.ApplicationLib.Handlers;
public class CreatePlayerHandler(IPlayerRepository repository) : ICreatePlayerHandler
{
    public async Task<Guid> HandleAsync(PlayerCreateCommand command)
    {
        var player = Player.Create(command.QuizId);
        await repository.AddAsync(player);

        return player.Id;
    }
}
