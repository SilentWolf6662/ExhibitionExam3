using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces
{
	public interface ICreateFactPageHandler
	{
        // Returnerer Id på den nye FactPage
        Task<Guid> HandleAsync(FactPageCreateCommand command);
	}
}
