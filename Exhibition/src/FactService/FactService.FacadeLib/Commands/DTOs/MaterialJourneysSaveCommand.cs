using FactService.FacadeLib.Queries.DTOs;

namespace FactService.FacadeLib.Commands.DTOs;

// Alle tingene, i den rækkefølge de vises. AsDraft = true gemmer som kladde, false udgiver til skærmene
public record MaterialJourneysSaveCommand(IReadOnlyList<MaterialJourneyDto> Journeys, bool AsDraft = false);
