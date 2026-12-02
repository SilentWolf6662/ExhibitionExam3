using System;
using System.Collections.Generic;
using System.Text;

namespace Exhibition.ContractsLib.Requests;
public record AnswerOptionCreateRequest(Guid QuestionId, string Context);
