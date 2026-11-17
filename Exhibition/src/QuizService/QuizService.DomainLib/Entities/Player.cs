using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.DomainLib.Entities
{
    public class Player
    {
        public Guid Id { get; set; }

        public Guid QuizId { get; set; }



    }
}
