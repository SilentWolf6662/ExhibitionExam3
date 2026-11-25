using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Commands.DTOs;
public record QuizCreateCommand(string Title, IEnumerable<NewQuestionDto> Questions);
