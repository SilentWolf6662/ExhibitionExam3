using Exhibition.SharedKernelLib.Exceptions;

namespace QuizService.DomainLib.Entities
{
    // En quiz med spørgsmål, koblet til en eller flere udstillinger
    public class Quiz
    {
        public Guid Id { get; private set; }

        public string Title { get; private set; } = string.Empty;

        private readonly List<Question> _questions = new();

        // Koblingerne til spørgsmål, bruges af EF Core til tabellen QuizQuestions
        public IReadOnlyList<Question> questions => _questions.AsReadOnly();

        private readonly List<QuizExhibition> _quizExhibitions = new();

        // Koblingerne til udstillinger, bruges af EF Core til tabellen QuizExhibitions
        public IReadOnlyList<QuizExhibition> QuizExhibitions => _quizExhibitions.AsReadOnly();

        // Id'er til udstillinger i Core-servicen, ikke objekter
        public IReadOnlyList<Guid> ExhibitionIds =>
            _quizExhibitions.Select(e => e.ExhibitionId).ToList();

        private Quiz() { } // Til EF Core

        public Quiz(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("En quiz skal have en titel");

            Id = Guid.NewGuid();
            Title = title.Trim();
        }

        public void AddQuestion(Question question)
        {
            if (question.Id == Guid.Empty)
                throw new DomainException("Ugyldigt spørgsmåls-id");

            if (ContainsQuestion(question.Id))
                throw new DomainException("Spørgsmålet er allerede i quizzen");

            // Nyt spørgsmål kommer altid sidst
            _questions.Add(question);
        }

        // Fjerner kun spørgsmålet fra quizzen, selve spørgsmålet findes stadig
        public void RemoveQuestion(Guid questionId)
        {
            if (_questions.RemoveAll(q => q.Id == questionId) == 0)
                throw new DomainException("Spørgsmålet findes ikke i denne quiz");
        }

        public bool ContainsQuestion(Guid questionId) => _questions.Any(q => q.Id == questionId);

        // Udstillingen tjekkes i ApplicationLib via Core, da domænet ikke må lave netværkskald
        public void AddExhibition(Guid exhibitionId)
        {
            if (exhibitionId == Guid.Empty)
                throw new DomainException("Ugyldigt udstillings-id");

            if (_quizExhibitions.Any(e => e.ExhibitionId == exhibitionId))
                throw new DomainException("Udstillingen er allerede tilknyttet quizzen");

            _quizExhibitions.Add(new QuizExhibition(exhibitionId));
        }

        public void RemoveExhibition(Guid exhibitionId) =>
            _quizExhibitions.RemoveAll(e => e.ExhibitionId == exhibitionId);

        // Samme regel som ved oprettelse
        public void Rename(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("En quiz skal have en titel");

            Title = title.Trim();
        }

        // En quiz uden spørgsmål kan ikke spilles
        public bool CanBePlayed => _questions.Count > 0;
    }
}
