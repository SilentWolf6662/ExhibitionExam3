using Exhibition.SharedKernelLib.Exceptions;

namespace QuizService.DomainLib.Entities
{
    // En svarmulighed, ejet af et spørgsmål
    public class AnswerOption
    {
        public Guid Id { get; private set; }
        public Guid QuestionId { get; private set; } // Spørgsmålet svarmuligheden hører til
        public string Context { get; private set; } = string.Empty;
        public int SortOrder { get; private set; } // Rækkefølgen svarene vises i

        private AnswerOption() { } // Til EF Core

        // Kun Question må oprette og ændre svarmuligheder (internal = kun i samme projekt)
        internal AnswerOption(Guid questionId, string context, int sortOrder)
        {
            Id = Guid.NewGuid();
            QuestionId = questionId;
            SetContext(context);
            SortOrder = sortOrder;
        }

        internal void Update(string context) => SetContext(context);

        private void SetContext(string context)
        {
            if (string.IsNullOrWhiteSpace(context))
                throw new DomainException("En svarmulighed skal have en indhold");

            Context = context.Trim();
        }
    }
}
