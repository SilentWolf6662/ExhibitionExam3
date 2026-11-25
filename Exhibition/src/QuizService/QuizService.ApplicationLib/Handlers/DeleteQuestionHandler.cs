using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.ApplicationLib.Handlers;

public class DeleteQuestionHandler(IQuestionRepository questions, IQuizRepository quizzes) : IDeleteQuestionHandler
{
    public async Task HandleAsync(QuestionDeleteCommand command)
    {
        // Spørgsmålet hentes kun for at finde dets quiz
        var question = await questions.GetByIdAsync(command.Id)
                       ?? throw new NotFoundException("Spørgsmålet findes ikke");

        var quiz = await quizzes.GetByIdAsync(question.QuizId)
                   ?? throw new NotFoundException("Quizzen findes ikke");

        // Domænet afviser, hvis quizzen så får under 2 spørgsmål
        quiz.RemoveQuestion(question.Id);

        await quizzes.UpdateAsync(quiz);
    }
}
