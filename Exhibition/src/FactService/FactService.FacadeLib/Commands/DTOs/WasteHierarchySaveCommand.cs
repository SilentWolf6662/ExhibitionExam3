using FactService.FacadeLib.Queries.DTOs;

namespace FactService.FacadeLib.Commands.DTOs;

// Alle fem trin, bedste løsning først. AsDraft = true gemmer som kladde, false udgiver til skærmene
public record WasteHierarchySaveCommand(IReadOnlyList<WasteStepDto> Steps, bool AsDraft = false);
