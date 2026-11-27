using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;

namespace QuizService.ApplicationLib.Handlers
{
    public class DeleteQuizHandler(IQuizRepository repository) : IDeleteQuizHandler
    {
        public async Task HandleAsync(QuizDeleteCommand command)
        {
            var quiz = await repository.GetByIdAsync(command.Id)
                             ?? throw new NotFoundException("Quizzen findes ikke");

            await repository.DeleteAsync(quiz);
        }
    }
}
