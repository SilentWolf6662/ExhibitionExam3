using QuizService.DomainLib.Entities;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using QuizService.ApplicationLib.Repositories;

namespace QuizService.ApplicationLib.Handlers;
public class CreateAnswerOptionHandler(IAnswerOptionRepository repository) : ICreateAnswerOptionHandler
{
    public async Task<Guid> HandleAsync(AnswerOptionCreateCommand command)
    {
        var answerOption = AnswerOption.Create(command.Context);
        await repository.AddAsync(answerOption);

        return answerOption.Id;
    }
}