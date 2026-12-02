using System;
using System.Collections.Generic;
using System.Text;

namespace Core.FacadeLib.Commands.DTOs
{
    public record ExhibitionCreateCommand(string Title, string? Description);
}
