using QuizService.FacadeLib.Queries.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Queries.Interfaces
{
    public interface IQuestionQueries
    {
        Task<IReadOnlyList<QuestionDto>> GetAllAsync();

        Task<QuestionDto?> GetQuestionByIdAsync(Guid id);

        // Alle spørgsmål der hører til én quiz
        Task<IReadOnlyList<QuestionDto>> GetByQuizIdAsync(Guid quizId);
    }
}
