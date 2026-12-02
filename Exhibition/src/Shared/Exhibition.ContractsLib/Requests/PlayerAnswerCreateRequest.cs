using System;
using System.Collections.Generic;
using System.Text;

namespace Exhibition.ContractsLib.Requests
{
    public record PlayerAnswerCreateRequest(Guid QuestionId, Guid AnswerOptionId);
}
