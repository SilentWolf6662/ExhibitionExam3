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
        // Domænet afviser en quiz med færre end 2 spørgsmål
        var quiz = Quiz.Create(
            command.Title,
            command.Questions.Select(q => new NewQuestion(q.Context, q.AnswerTexts.ToList(), q.CorrectAnswerIndex)));

        await repository.AddAsync(quiz);

        return quiz.Id;
    }
}
