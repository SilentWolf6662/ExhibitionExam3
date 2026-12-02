using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;
using FactService.FacadeLib.Queries.Interfaces;

namespace FactService.ApplicationLib.Handlers;

public class SetFactPageButtonHandler(IFactPageRepository repository, IFactPageQueries queries) : ISetFactPageButtonHandler
{
    public async Task HandleAsync(SetFactPageButtonCommand command)
    {
        var factPage = await repository.GetByIdAsync(command.FactPageId)
                       ?? throw new NotFoundException("Faktasiden findes ikke");

        // Domænet tjekker koblingen, knappens nummer og teksten
        factPage.SetExhibitionButton(command.ExhibitionId, command.Slot, command.Text);

        // Hver knap kan kun åbne én faktaside pr. udstilling.
        // Havde en anden faktaside knappen, mister den den (knappen "flyttes" hertil)
        if (command.Slot is { } slot)
        {
            var others = (await queries.GetFactPagesByExhibitionIdAsync(command.ExhibitionId))
                .Where(p => p.Id != factPage.Id &&
                            p.Buttons.Any(b => b.ExhibitionId == command.ExhibitionId && b.Slot == slot));

            foreach (var other in others)
            {
                var otherPage = await repository.GetByIdAsync(other.Id);
                if (otherPage is null)
                    continue;

                otherPage.SetExhibitionButton(command.ExhibitionId, null, null);
                await repository.UpdateAsync(otherPage);
            }
        }

        await repository.UpdateAsync(factPage);
    }
}
