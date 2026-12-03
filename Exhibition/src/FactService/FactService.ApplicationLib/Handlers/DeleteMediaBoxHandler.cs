using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;

namespace FactService.ApplicationLib.Handlers
{
    public class DeleteMediaBoxHandler(IMediaBoxRepository mediaBoxes, IFactPageRepository factPages) : IDeleteMediaBoxHandler
    {
        public async Task HandleAsync(MediaBoxDeleteCommand command)
        {
            // Hent mediaBox og factPage
            var mediaBox = await mediaBoxes.GetByIdAsync(command.Id)
                           ?? throw new NotFoundException("MediaBox findes ikke");
            var factPage = await factPages.GetByIdAsync(mediaBox.FactPageId)
                       ?? throw new NotFoundException("FactPage findes ikke");

            // Faktasiden fjerner medieboksen
            factPage.RemoveMediaBox(mediaBox.Id);

            await factPages.UpdateAsync(factPage);
        }
    }
}
