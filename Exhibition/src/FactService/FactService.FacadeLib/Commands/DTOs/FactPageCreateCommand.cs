namespace FactService.FacadeLib.Commands.DTOs;

public record FactPageCreateCommand(string Title, IEnumerable<NewFactBoxDto> FactBoxes, IEnumerable<NewMediaBoxDto> MediaBoxes);