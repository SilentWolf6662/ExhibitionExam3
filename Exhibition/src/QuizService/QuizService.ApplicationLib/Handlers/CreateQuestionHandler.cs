using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.ApplicationLib.Handlers;

public class CreateQuestionHandler(IQuizRepository quizzes) : ICreateQuestionHandler
{
    public async Task<Guid> HandleAsync(QuestionCreateCommand command)
    {
        var quiz = await quizzes.GetByIdAsync(command.QuizId)
                   ?? throw new NotFoundException("Quizzen findes ikke");

        // Quizzen opretter spørgsmålet, så det kun hører til den
        var question = quiz.AddQuestion(
            new NewQuestion(command.Context, command.AnswerTexts.ToList(), command.CorrectAnswerIndex));

        await quizzes.UpdateAsync(quiz);

        return question.Id;
    }
}
