using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;

namespace FactService.ApplicationLib.Handlers
{
    public class DeleteFactPageHandler(IFactPageRepository repository) : IDeleteFactPageHandler
    {
        public async Task HandleAsync(FactPageDeleteCommand command)
        {
            var factPage = await repository.GetByIdAsync(command.Id)
                             ?? throw new NotFoundException("Faktaside findes ikke");

            await repository.DeleteAsync(factPage);
        }
    }
}
