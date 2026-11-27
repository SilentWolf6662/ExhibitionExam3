using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.ApplicationLib.Handlers;

public class UpdateQuestionHandler(IQuestionRepository repository) : IUpdateQuestionHandler
{
    public async Task HandleAsync(QuestionUpdateCommand command)
    {
        var question = await repository.GetByIdAsync(command.Id)
                       ?? throw new NotFoundException("Spørgsmålet findes ikke");

        // Domænet tjekker reglerne (fx at teksten er påkrævet)
        question.Update(command.Context, command.AnswerTexts, command.CorrectAnswerIndex);

        await repository.UpdateAsync(question);
    }
}
