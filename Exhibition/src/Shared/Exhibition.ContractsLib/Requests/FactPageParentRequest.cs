namespace Exhibition.ContractsLib.Requests;

// ParentFactPageId: forsiden faktasiden skal være underside af. null = ikke en underside
public record FactPageParentRequest(Guid? ParentFactPageId);
