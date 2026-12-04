using System.Text.RegularExpressions;
using Exhibition.SharedKernelLib.Exceptions;

namespace QuizService.DomainLib.Entities
{
    // Et spørgsmål med svarmuligheder, ejet af én quiz
    public class Question
    {
        // Forklaringen vises på touchskærmen efter svaret, så den skal være kort
        public const int MaxExplanationLength = 300;

        public Guid Id { get; private set; }
        public Guid QuizId { get; private set; } // Spørgsmålet hører kun til denne quiz
        // Stiger med 1 hver gang den gemmes. Repository bruger den til optimistisk concurrency
        public int Version { get; private set; }
        public string Context { get; private set; } = string.Empty;
        public Guid CorrectAnswerId { get; private set; }

        // Ottos korte forklaring, som gæsten ser efter sit svar (rigtigt eller forkert)
        public string Explanation { get; private set; } = string.Empty;

        private readonly List<AnswerOption> _answerOptions = new();
        // Udefra kan listen læses, men ikke ændres. Sorteres, da databasen ikke husker rækkefølgen
        public IReadOnlyList<AnswerOption> AnswerOptions => _answerOptions.OrderBy(o => o.SortOrder).ToList().AsReadOnly();

        // Bruges af Player til at bedømme et svar
        public bool IsCorrect(Guid answerOptionId) => answerOptionId == CorrectAnswerId;

        // Bruges af Player til at afvise svar der ikke hører til spørgsmålet
        public bool HasAnswerOption(Guid answerOptionId) => _answerOptions.Any(o => o.Id == answerOptionId);

        private Question() { } // Til EF Core

        // Et spørgsmål med svarmuligheder, ejet af én quiz
        internal Question(Guid quizId, string context, IEnumerable<string> answerTexts, int correctAnswerIndex, string explanation)
        {
            Id = Guid.NewGuid();
            QuizId = quizId;
            Update(context, answerTexts, correctAnswerIndex, explanation);
        }

        // Retter spørgsmålet i den quiz det hører til
        public void Update(string context, IEnumerable<string> answerTexts, int correctAnswerIndex, string explanation)
        {
            if (string.IsNullOrWhiteSpace(context))
                throw new DomainException("Et spørgsmål skal have en tekst");

            if (string.IsNullOrWhiteSpace(explanation))
                throw new DomainException("Et spørgsmål skal have en kort forklaring, som gæsten ser efter sit svar");

            if (explanation.Trim().Length > MaxExplanationLength)
                throw new DomainException($"Forklaringen må højst være {MaxExplanationLength} tegn");

            var options = answerTexts.Select((t, i) => new AnswerOption(Id, t, i)).ToList();

            if (options.Count < 2)
                throw new DomainException("Et spørgsmål skal have mindst 2 svarmuligheder");

            if (correctAnswerIndex < 0 || correctAnswerIndex >= options.Count)
                throw new DomainException("Det rigtige svar skal være en af svarmulighederne");

            // Forklaringen vises efter hvert svar. Står det rigtige svar i den, kan gæsten bare tage quizzen igen
            if (RevealsAnswer(explanation, options[correctAnswerIndex].Context))
                throw new DomainException("Forklaringen må ikke afsløre det rigtige svar. Forklar hvorfor i stedet");

            // Felterne sættes først når alt er tjekket, så et fejlet Update ikke efterlader et halvt spørgsmål
            Context = context.Trim();
            Explanation = explanation.Trim();
            _answerOptions.Clear();
            _answerOptions.AddRange(options);
            CorrectAnswerId = options[correctAnswerIndex].Id;
        }

        // Står hele det rigtige svar i forklaringen som selvstændige ord (store/små bogstaver er ligegyldige).
        // Hele ord, så fx svaret "Ja" ikke rammer ordet "jagt"
        public static bool RevealsAnswer(string explanation, string correctAnswer) =>
            !string.IsNullOrWhiteSpace(correctAnswer)
            && Regex.IsMatch(explanation, $@"(?<!\w){Regex.Escape(correctAnswer.Trim())}(?!\w)", RegexOptions.IgnoreCase);

        // Spørgsmålet som det ser ud i en udgivet quiz (se PublishedQuiz)
        internal PublishedQuestion ToPublished() =>
            new(Id, Context, Explanation, CorrectAnswerId,
                AnswerOptions.Select(o => new PublishedAnswerOption(o.Id, o.Context)).ToList());

        // Genskaber et spørgsmål fra den udgivne udgave med samme id'er
        internal static Question FromPublished(Guid quizId, PublishedQuestion published)
        {
            var question = new Question { Id = published.Id, QuizId = quizId };
            question.RestoreFrom(published);
            return question;
        }

        // Sætter spørgsmålet tilbage til den udgivne udgave. Svarmuligheder med samme id rettes,
        // så EF Core ikke får to objekter med samme nøgle
        internal void RestoreFrom(PublishedQuestion published)
        {
            Context = published.Context;
            Explanation = published.Explanation;
            CorrectAnswerId = published.CorrectAnswerId;

            _answerOptions.RemoveAll(o => published.AnswerOptions.All(p => p.Id != o.Id));
            for (var i = 0; i < published.AnswerOptions.Count; i++)
            {
                var option = published.AnswerOptions[i];
                var existing = _answerOptions.FirstOrDefault(o => o.Id == option.Id);
                if (existing is null)
                    _answerOptions.Add(new AnswerOption(option.Id, Id, option.Context, i));
                else
                    existing.Restore(option.Context, i);
            }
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
