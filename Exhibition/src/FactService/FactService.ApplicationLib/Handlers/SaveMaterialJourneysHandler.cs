using FactService.ApplicationLib.Repositories;
using FactService.DomainLib.Entities;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;

namespace FactService.ApplicationLib.Handlers;

public class SaveMaterialJourneysHandler(IPageContentRepository repository) : ISaveMaterialJourneysHandler
{
    public async Task HandleAsync(MaterialJourneysSaveCommand command)
    {
        // Domænet tjekker reglerne for hver ting og replik (fx at det rigtige svar findes)
        var journeys = (command.Journeys ?? [])
            .Select(j => new MaterialJourney(j.Name, j.Emoji,
                (j.Lines ?? [])
                    .Select(l => new JourneyLine(l.Text, l.Emoji, l.Pose, l.Mirrored, l.Answers, l.CorrectAnswer, l.Explanation))
                    .ToList()))
            .ToList();

        var existing = await repository.GetByKeyAsync(PageContent.MaterialJourneysKey);
        var content = existing ?? PageContent.Create(PageContent.MaterialJourneysKey);

        // Kladde eller udgivelse, se PageContent
        content.SetMaterialJourneys(journeys, command.AsDraft);

        if (existing is null)
            await repository.CreateAsync(content);
        else
            await repository.UpdateAsync(content);
    }
}
