using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Exhibition.SharedKernelLib.Exceptions;

namespace QuizService.ApplicationLib.Handlers;
public class CreatePlayerHandler(IPlayerRepository repository, IQuizRepository quizzes) : ICreatePlayerHandler
{
    public async Task<Guid> HandleAsync(PlayerCreateCommand command)
    {
        var quiz = await quizzes.GetByIdAsync(command.QuizId)
                   ?? throw new NotFoundException("Quizzen findes ikke");
        // Gæster spiller den udgivne udgave, en forhåndsvisning fra admin spiller kladden
        var player = Player.Create(quiz.VersionFor(command.IsPreview), command.IsPreview);
        await repository.AddAsync(player);

        return player.Id;
    }
}
