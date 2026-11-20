using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.ApplicationLib.Handlers;
public class UpdateAnswerOptionHandler(IAnswerOptionRepository repository) : IUpdateAnswerOptionHandler
{
    public async Task HandleAsync(AnswerOptionUpdateCommand command)
    {
        var answerOption = await repository.GetByIdAsync(command.Id)
                       ?? throw new NotFoundException("Svarmuligheden findes ikke");

        // Domænet tjekker reglerne (fx at context er påkrævet)
        answerOption.Update(command.Context);

        await repository.UpdateAsync(answerOption);
    }
}
