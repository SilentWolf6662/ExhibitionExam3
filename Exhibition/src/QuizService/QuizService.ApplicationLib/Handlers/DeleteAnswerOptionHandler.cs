using QuizService.ApplicationLib.Repositories;
using QuizService.FacadeLib.Commands.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Exhibition.SharedKernelLib.Exceptions;
using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.ApplicationLib.Handlers;
public class DeleteAnswerOptionHandler(IAnswerOptionRepository repository) : IDeleteAnswerOptionHandler
{
    public async Task HandleAsync(AnswerOptionDeleteCommand command)
    {
        var answerOption = await repository.GetByIdAsync(command.Id)
                       ?? throw new NotFoundException("Svarmulighed findes ikke");

        await repository.DeleteAsync(answerOption);
    }
}