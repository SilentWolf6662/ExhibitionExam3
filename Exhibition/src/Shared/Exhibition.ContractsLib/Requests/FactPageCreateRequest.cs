namespace Exhibition.ContractsLib.Requests;

public record FactPageCreateRequest(string Title, List<FactBoxCreateRequest>? FactBoxes, List<MediaBoxCreateRequest>? MediaBoxes);
