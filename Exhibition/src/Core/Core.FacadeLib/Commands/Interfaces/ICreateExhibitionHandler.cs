using Core.FacadeLib.Commands.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.FacadeLib.Commands.Interfaces
{
    public interface ICreateExhibitionHandler
    {
        // Returnerer Id på den nye udstilling
        Task<Guid> HandleAsync(ExhibitionCreateCommand command);
    }
}
