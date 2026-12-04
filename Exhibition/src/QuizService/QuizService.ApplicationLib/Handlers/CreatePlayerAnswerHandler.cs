using Exhibition.ContractsLib.Events;
using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Events;
using QuizService.ApplicationLib.Repositories;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;

namespace QuizService.ApplicationLib.Handlers;

public class CreatePlayerAnswerHandler(
    IPlayerRepository players,
    IQuizRepository quizzes,
    IEventPublisher events) : ICreatePlayerAnswerHandler
{
    public async Task<PlayerAnswerResultDto> HandleAsync(PlayerAnswerCreateCommand command)
    {
        var player = await players.GetByIdAsync(command.PlayerId)
                     ?? throw new NotFoundException("Spilleren findes ikke");

        var storedQuiz = await quizzes.GetByIdAsync(player.QuizId)
                         ?? throw new NotFoundException("Quizzen findes ikke");

        // Svaret bedømmes efter den udgave spilleren ser: den udgivne, eller kladden ved forhåndsvisning
        var quiz = storedQuiz.VersionFor(player.IsPreview);

        // Player finder selv spørgsmålet i quizzen og tjekker alle reglerne
        var answer = player.Answer(quiz, command.QuestionId, command.AnswerOptionId);

        await players.UpdateAsync(player);

        // Sidste svar: fortæl Core, at quizzen er gennemført, så highscoren kan registreres.
        // Sendes først efter spilleren er gemt, så Core aldrig får et resultat QuizService ikke selv har
        // En forhåndsvisning fra admin-siden kommer ikke på highscoren
        if (player.IsFinished && !player.IsPreview)
            await events.PublishAsync("quiz-completed", new QuizCompletedEvent(
                player.Id, player.QuizId, player.CorrectAnswers, player.TotalQuestions, player.FinishedAt!.Value));

        // Player.Answer har allerede tjekket, at spørgsmålet findes i quizzen
        var question = quiz.Questions.First(q => q.Id == command.QuestionId);

        return new PlayerAnswerResultDto(answer.IsCorrect, question.Explanation);
    }
}
