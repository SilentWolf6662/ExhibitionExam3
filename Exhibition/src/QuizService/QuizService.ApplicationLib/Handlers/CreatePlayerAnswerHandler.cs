using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;

namespace QuizService.ApplicationLib.Handlers;

public class CreatePlayerAnswerHandler(
    IPlayerRepository players,
    IQuizRepository quizzes) : ICreatePlayerAnswerHandler
{
    public async Task<bool> HandleAsync(PlayerAnswerCreateCommand command)
    {
        var player = await players.GetByIdAsync(command.PlayerId)
                     ?? throw new NotFoundException("Spilleren findes ikke");

        var quiz = await quizzes.GetByIdAsync(player.QuizId)
                   ?? throw new NotFoundException("Quizzen findes ikke");

        // Player finder selv spørgsmålet i quizzen og tjekker alle reglerne
        var answer = player.Answer(quiz, command.QuestionId, command.AnswerOptionId);

        await players.UpdateAsync(player);

        return answer.IsCorrect;
    }
}
