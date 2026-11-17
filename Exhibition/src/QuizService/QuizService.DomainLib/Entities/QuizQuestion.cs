namespace QuizService.DomainLib.Entities
{
    // Kobler en quiz til et spørgsmål, da et spørgsmål kan være i flere quizzer
    public class QuizQuestion
    {
        public Guid QuestionId { get; private set; }
        public int SortOrder { get; private set; } // Rækkefølgen spørgsmålene stilles i

        private QuizQuestion() { } // Til EF Core

        // Kun Quiz må oprette koblingen
        internal QuizQuestion(Guid questionId, int sortOrder)
        {
            QuestionId = questionId;
            SortOrder = sortOrder;
        }
    }
}
