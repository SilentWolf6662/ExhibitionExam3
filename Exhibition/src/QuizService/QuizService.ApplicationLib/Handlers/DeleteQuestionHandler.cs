using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.ApplicationLib.Handlers;

public class DeleteQuestionHandler(IQuestionRepository repository) : IDeleteQuestionHandler
{
    public async Task HandleAsync(QuestionDeleteCommand command)
    {
        var question = await repository.GetByIdAsync(command.Id)
                         ?? throw new NotFoundException("Question findes ikke");

        await repository.DeleteAsync(question);
    }
}
