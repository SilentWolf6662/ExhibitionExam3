using QuizService.DomainLib.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.ApplicationLib.Repositories;
public interface IAnswerOptionRepository
{
    Task AddAsync(AnswerOption answerOption);

    // Returnerer null hvis svarmulighed ikke findes
    Task<AnswerOption?> GetByIdAsync(Guid id);

    Task UpdateAsync(AnswerOption answerOption);

    Task DeleteAsync(AnswerOption answerOption);
}
