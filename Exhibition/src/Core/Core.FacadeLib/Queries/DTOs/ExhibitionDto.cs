using System;
using System.Collections.Generic;
using System.Text;

namespace Core.FacadeLib.Queries.DTOs
{
    public record ExhibitionDto(Guid Id, string Title, string? Description);
}
