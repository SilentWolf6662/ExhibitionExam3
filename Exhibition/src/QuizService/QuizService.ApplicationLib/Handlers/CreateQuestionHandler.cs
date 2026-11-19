using QuizService.DomainLib.Entities;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using QuizService.ApplicationLib.Repositories;

namespace QuizService.ApplicationLib.Handlers;
public class CreateQuestionHandler(IQuestionRepository repository) : ICreateQuestionHandler
{
    public async Task<Guid> HandleAsync(QuestionCreateCommand command)
    {
        var question = Question.Create(command.Context,  command.AnswerTexts, command.CorrectAnswerIndex);
        await repository.AddAsync(question);

        return question.Id;
    }
}
