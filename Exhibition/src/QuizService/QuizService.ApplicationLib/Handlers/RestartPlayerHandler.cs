    using Exhibition.SharedKernelLib.Exceptions;
    using QuizService.ApplicationLib.Repositories;
    using QuizService.FacadeLib.Commands.DTOs;
    using QuizService.FacadeLib.Commands.Interfaces;



    namespace QuizService.ApplicationLib.Handlers
    {
        // "Prøv igen": samme spiller starter forfra på quizzen
        public class RestartPlayerHandler(IPlayerRepository players, IQuizRepository quizzes) : IRestartPlayerHandler
        {
            public async Task HandleAsync(PlayerRestartCommand command)
            {
                var player = await players.GetByIdAsync(command.PlayerId)
                             ?? throw new NotFoundException("Spilleren findes ikke");

                var quiz = await quizzes.GetByIdAsync(player.QuizId)
                           ?? throw new NotFoundException("Quizzen findes ikke");

                // Player tjekker selv, at quizzen er gennemført, før den nulstilles
                player.Restart(quiz.VersionFor(player.IsPreview));

                await players.UpdateAsync(player);
            }
        }
    }

