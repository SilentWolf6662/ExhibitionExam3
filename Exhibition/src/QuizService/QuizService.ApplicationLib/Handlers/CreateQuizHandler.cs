using System;
using System.Collections.Generic;
using System.Text;
using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;

namespace QuizService.ApplicationLib.Handlers;
public class CreateQuizHandler(IQuizRepository repository) : ICreateQuizHandler
{
    public async Task<Guid> HandleAsync(QuizCreateCommand command)
    {
        var quiz = Quiz.Create(command.Title);

        await repository.AddAsync(quiz);

        return quiz.Id;
    }
}
