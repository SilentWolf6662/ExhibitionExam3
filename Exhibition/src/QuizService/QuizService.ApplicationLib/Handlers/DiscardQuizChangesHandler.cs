using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;

namespace QuizService.ApplicationLib.Handlers;

public class DiscardQuizChangesHandler(IQuizRepository quizzes, IQuestionRepository questions) : IDiscardQuizChangesHandler
{
    public async Task HandleAsync(DiscardQuizChangesCommand command)
    {
        var quiz = await quizzes.GetByIdAsync(command.QuizId)
                   ?? throw new NotFoundException("Quizzen findes ikke");

        // Domænet sætter titel og spørgsmål tilbage. Quizzen gemmer nye og slettede spørgsmål,
        // og de rettede spørgsmål gemmes for sig
        var restored = quiz.DiscardChanges();

        await quizzes.UpdateAsync(quiz);

        foreach (var question in restored)
            await questions.UpdateAsync(question);
    }
}
