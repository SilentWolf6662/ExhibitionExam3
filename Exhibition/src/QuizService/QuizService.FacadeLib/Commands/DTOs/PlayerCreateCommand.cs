using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Commands.DTOs
{
    // IsPreview: forhåndsvisning fra admin-siden, så resultatet ikke kommer på highscoren
    public record PlayerCreateCommand(Guid QuizId, bool IsPreview = false);
}
