using System;
using System.Collections.Generic;
using System.Text;
using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;

namespace QuizService.ApplicationLib.Handlers;

public class DeletePlayerHandler(IPlayerRepository repository) : IDeletePlayerHandler
{
    public async Task HandleAsync(PlayerDeleteCommand command)
    {
        var player = await repository.GetByIdAsync(command.Id)
                       ?? throw new NotFoundException("Spilleren findes ikke");

        await repository.DeleteAsync(player);
    }
}
