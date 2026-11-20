using Exhibition.SharedKernelLib.Exceptions;

namespace QuizService.DomainLib.Entities
{
    // En svarmulighed, ejet af et spørgsmål
    public class AnswerOption
    {
        public Guid Id { get; private set; }
        public string Context { get; private set; } = string.Empty;
        public int SortOrder { get; private set; } // Rækkefølgen svarene vises i

        private AnswerOption() { } // Til EF Core

        // Kun Question må oprette svarmuligheder (internal = kun i samme projekt)
        internal AnswerOption(string context, int sortOrder)
        {
            if (string.IsNullOrWhiteSpace(context))
                throw new DomainException("Et svarmulighed skal have en tekst");

            Id = Guid.NewGuid();
            Context = context.Trim();
            SortOrder = sortOrder;
        }

        public static AnswerOption Create(string context)
        {
            var answerOption = new AnswerOption(context,0);
            return answerOption;
        }

        public void Update(string context)
        {
            if (string.IsNullOrWhiteSpace(context))
                throw new DomainException("Et svarmulighed skal have en context");

            Context = context.Trim();
        }


    }
}
