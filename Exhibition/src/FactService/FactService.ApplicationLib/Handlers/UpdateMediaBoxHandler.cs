using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;

namespace FactService.ApplicationLib.Handlers;

public class UpdateMediaBoxHandler(IMediaBoxRepository repository) : IUpdateMediaBoxHandler
{
    public async Task HandleAsync(MediaBoxUpdateCommand command)
    {
        var mediaBox = await repository.GetByIdAsync(command.Id)
                       ?? throw new NotFoundException("MediaBox findes ikke");

        // Domænet tjekker reglerne (fx at teksten er påkrævet)
        mediaBox.Update(command.Context, command.MediaUrl);

        await repository.UpdateAsync(mediaBox);
    }
}