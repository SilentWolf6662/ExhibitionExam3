using System;
using System.Collections.Generic;
using System.Text;

namespace Exhibition.ContractsLib.Requests;
// IsPreview: forhåndsvisning fra admin-siden, så resultatet ikke kommer på highscoren
public record PlayerCreateRequest(Guid QuizId, bool IsPreview = false);