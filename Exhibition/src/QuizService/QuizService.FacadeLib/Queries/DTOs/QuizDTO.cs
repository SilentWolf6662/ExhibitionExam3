using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Queries.DTOs
{
    public record QuizDto(Guid Id, string Title, IReadOnlyList<Guid> ExhibitionIds);
}
