using Exhibition.SharedKernelLib.Exceptions;

namespace QuizService.DomainLib.Entities
{
    // En quiz med spørgsmål, koblet til en eller flere udstillinger
    public class Quiz
    {
        public Guid Id { get; private set; }
        // Stiger med 1 hver gang den gemmes. Repository bruger den til optimistisk concurrency
        public int Version { get; private set; }

        public string Title { get; private set; } = string.Empty;

        private readonly List<Question> _questions = new();

        // Quizzens spørgsmål. Quizzen ejer dem, og de ligger i tabellen Questions med QuizId
        public IReadOnlyList<Question> Questions => _questions.AsReadOnly();

        private readonly List<QuizExhibition> _quizExhibitions = new();

        // Koblingerne til udstillinger, bruges af EF Core til tabellen QuizExhibitions
        public IReadOnlyList<QuizExhibition> QuizExhibitions => _quizExhibitions.AsReadOnly();

        // Id'er til udstillinger i Core-servicen, ikke objekter
        public IReadOnlyList<Guid> ExhibitionIds =>
            _quizExhibitions.Select(e => e.ExhibitionId).ToList();
        public const int MinQuestions = 2;

        private Quiz() { } // Til EF Core

        private Quiz(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("En quiz skal have en titel");

            Id = Guid.NewGuid();
            Update(title);
        }


        // En quiz oprettes altid med mindst 2 spørgsmål
        public static Quiz Create(string title, IEnumerable<NewQuestion> questions)
        {
            var list = questions.ToList();
            if (list.Count < MinQuestions)
                throw new DomainException($"En quiz skal have mindst {MinQuestions} spørgsmål");

            var quiz = new Quiz(title);
            foreach (var q in list)
                quiz.AddQuestion(q);

            return quiz;
        }

        // Spørgsmålet oprettes af quizzen og kan kun bruges her. Kommer altid sidst
        public Question AddQuestion(NewQuestion data)
        {
            var question = new Question(Id, data.Context, data.AnswerTexts, data.CorrectAnswerIndex);
            _questions.Add(question);
            return question;
        }

        // Spørgsmålet slettes helt, da det kun hører til denne quiz
        public void RemoveQuestion(Guid questionId)
        {
            if (!ContainsQuestion(questionId))
                throw new DomainException("Spørgsmålet findes ikke i denne quiz");

            if (_questions.Count <= MinQuestions)
                throw new DomainException($"En quiz skal have mindst {MinQuestions} spørgsmål");

            _questions.RemoveAll(q => q.Id == questionId);
        }

        // Bruges af Player og handlers til at finde et spørgsmål i quizzen
        public Question GetQuestion(Guid questionId) =>
            _questions.FirstOrDefault(q => q.Id == questionId)
            ?? throw new DomainException("Spørgsmålet hører ikke til quizzen");

        public void Update(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("En quiz skal have en titel");

            Title = title.Trim();
        }
        public void Rename(string title)
        {
            // Samme regel som ved oprettelse
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("En quiz skal have en titel");

            Title = title.Trim();
        }

        

       

        public bool ContainsQuestion(Guid questionId) => _questions.Any(q => q.Id == questionId);

        // En quiz uden spørgsmål kan ikke spilles
        public bool CanBePlayed => _questions.Count > 0;

        // Kobler quizzen til en udstilling i Core-servicen
        public void LinkToExhibition(Guid exhibitionId)
        {
            if (exhibitionId == Guid.Empty)
                throw new DomainException("Ugyldigt udstillings-id");

            if (IsLinkedTo(exhibitionId))
                throw new DomainException("Quizzen er allerede koblet til udstillingen");

            _quizExhibitions.Add(new QuizExhibition(exhibitionId));
        }

        // Fjerner kun koblingen, selve udstillingen findes stadig
        public void UnlinkFromExhibition(Guid exhibitionId)
        {
            if (!IsLinkedTo(exhibitionId))
                throw new DomainException("Quizzen er ikke koblet til udstillingen");

            _quizExhibitions.RemoveAll(e => e.ExhibitionId == exhibitionId);
        }

        public bool IsLinkedTo(Guid exhibitionId) => _quizExhibitions.Any(e => e.ExhibitionId == exhibitionId);
    }
}
