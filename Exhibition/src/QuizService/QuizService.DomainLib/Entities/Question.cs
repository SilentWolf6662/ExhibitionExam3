using Exhibition.SharedKernelLib.Exceptions;

namespace QuizService.DomainLib.Entities
{
    // Et spørgsmål med svarmuligheder. Eget aggregate, så det kan genbruges i flere quizzer
    public class Question
    {
        public Guid Id { get; private set; }
        public string Context { get; private set; } = string.Empty;
        public Guid CorrectAnswerId { get; private set; }

        private readonly List<AnswerOption> _answerOptions = new();
        // Udefra kan listen læses, men ikke ændres. Sorteres, da databasen ikke husker rækkefølgen
        public IReadOnlyList<AnswerOption> AnswerOptions => _answerOptions.OrderBy(o => o.SortOrder).ToList().AsReadOnly();

        // Bruges af Player til at bedømme et svar
        public bool IsCorrect(Guid answerOptionId) => answerOptionId == CorrectAnswerId;

        // Bruges af Player til at afvise svar der ikke hører til spørgsmålet
        public bool HasAnswerOption(Guid answerOptionId) => _answerOptions.Any(o => o.Id == answerOptionId);

        private Question() { } // Til EF Core

        // Spørgsmål oprettes for sig selv, så de kan genbruges i flere quizzer
        public Question(string context, IEnumerable<string> answerTexts, int correctAnswerIndex)
        {
            Id = Guid.NewGuid();
            Update(context, answerTexts, correctAnswerIndex);
        }

        public static Question Create(string context, IEnumerable<string> answerTexts, int correctAnswerIndex)
        {
            var question = new Question(context, answerTexts, correctAnswerIndex);
            return question;
        }

        // Rettelser slår igennem i alle quizzer, der bruger spørgsmålet
        public void Update(string context, IEnumerable<string> answerTexts, int correctAnswerIndex)
        {
            if (string.IsNullOrWhiteSpace(context))
                throw new DomainException("Et spørgsmål skal have en tekst");

            var options = answerTexts.Select((t, i) => new AnswerOption(Id, t, i)).ToList();

            if (options.Count < 2)
                throw new DomainException("Et spørgsmål skal have mindst 2 svarmuligheder");

            if (correctAnswerIndex < 0 || correctAnswerIndex >= options.Count)
                throw new DomainException("Det rigtige svar skal være en af svarmulighederne");

            // Felterne sættes først når alt er tjekket, så et fejlet Update ikke efterlader et halvt spørgsmål
            Context = context.Trim();
            _answerOptions.Clear();
            _answerOptions.AddRange(options);
            CorrectAnswerId = options[correctAnswerIndex].Id;
        }

        // Tilføjer en svarmulighed sidst i rækkefølgen
        public AnswerOption AddAnswerOption(string context)
        {
            var sortOrder = _answerOptions.Count == 0 ? 0 : _answerOptions.Max(o => o.SortOrder) + 1;
            var option = new AnswerOption(Id, context, sortOrder);

            _answerOptions.Add(option);
            return option;
        }

        public void UpdateAnswerOption(Guid answerOptionId, string context) =>
            GetAnswerOption(answerOptionId).Update(context);

        public void RemoveAnswerOption(Guid answerOptionId)
        {
            var option = GetAnswerOption(answerOptionId);

            if (option.Id == CorrectAnswerId)
                throw new DomainException("Det rigtige svar kan ikke slettes");

            if (_answerOptions.Count <= 2)
                throw new DomainException("Et spørgsmål skal have mindst 2 svarmuligheder");

            _answerOptions.Remove(option);
        }

        private AnswerOption GetAnswerOption(Guid answerOptionId) =>
            _answerOptions.FirstOrDefault(o => o.Id == answerOptionId)
            ?? throw new DomainException("Svarmuligheden hører ikke til spørgsmålet");
    }
}
