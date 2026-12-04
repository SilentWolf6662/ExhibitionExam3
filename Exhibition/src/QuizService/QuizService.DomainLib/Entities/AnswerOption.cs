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

        // Genskaber en svarmulighed fra en udgivet quiz med samme id
        internal AnswerOption(Guid id, Guid questionId, string context, int sortOrder) : this(questionId, context, sortOrder)
        {
            Id = id;
        }

        internal void Update(string context) => SetContext(context);

        internal void Restore(string context, int sortOrder)
        {
            SetContext(context);
            SortOrder = sortOrder;
        }

        private void SetContext(string context)
        {
            if (string.IsNullOrWhiteSpace(context))
                throw new DomainException("En svarmulighed skal have et indhold");

            Context = context.Trim();
        }
    }
}
