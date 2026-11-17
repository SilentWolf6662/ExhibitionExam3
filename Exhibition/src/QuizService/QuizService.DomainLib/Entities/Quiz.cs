using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.DomainLib.Entities
{
    public class Quiz
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = "";

        public List<Guid> QuestionsId { get; set; } = new();

        public List<Guid> ExhibitionId { get; set; } = new();
    }
}
