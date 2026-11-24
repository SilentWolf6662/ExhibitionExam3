using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;

namespace QuizService.ApplicationLib.Handlers;

public class CreatePlayerAnswerHandler(
    IPlayerRepository players,
    IQuizRepository quizzes,
    IQuestionRepository questions) : ICreatePlayerAnswerHandler
{
    public async Task<bool> HandleAsync(PlayerAnswerCreateCommand command)
    {
        var player = await players.GetByIdAsync(command.PlayerId)
                     ?? throw new NotFoundException("Spiller findes ikke");

        var quiz = await quizzes.GetByIdAsync(player.QuizId)
                   ?? throw new NotFoundException("Quiz findes ikke");

        var question = await questions.GetByIdAsync(command.QuestionId)
                       ?? throw new NotFoundException("Spørgsmål findes ikke");

        // Player tjekker selv alle reglerne
        var answer = player.Answer(quiz, question, command.AnswerOptionId);

        await players.UpdateAsync(player);

        return answer.IsCorrect;
    }
}
