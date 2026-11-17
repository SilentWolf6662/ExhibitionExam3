using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.DomainLib.Entities
{
    public class Question
    {
        public Guid Id { get; set; }

        public List<Guid> AnswerOption { get; set; } = new(); 

    }
}
