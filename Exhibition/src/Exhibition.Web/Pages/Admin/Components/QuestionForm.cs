using System.Text.RegularExpressions;
using Exhibition.ContractsLib.Requests;
using Exhibition.ContractsLib.Responses;

namespace Exhibition.Web.Pages.Admin.Components
{
    // Det et spørgsmål indeholder, mens det rettes på admin-siderne.
    // Svarene er objekter (ikke strings), så de kan bindes til tekstfelter i en løkke
    public class QuestionForm
    {
        public const int MinAnswers = 2;
        public const int MaxAnswers = 6;

        // Samme grænse som domænet (Question.MaxExplanationLength)
        public const int MaxExplanationLength = 300;

        public string Context { get; set; } = "";

        // Ottos korte forklaring, som gæsten ser efter sit svar
        public string Explanation { get; set; } = "";
        public List<AnswerField> Answers { get; } = [];
        public int CorrectIndex { get; set; }

        public class AnswerField
        {
            public string Text { get; set; } = "";
        }

        // Nyt spørgsmål med to tomme svar
        public static QuestionForm Empty()
        {
            var form = new QuestionForm();
            form.AddAnswer();
            form.AddAnswer();
            return form;
        }

        // Et eksisterende spørgsmål fra API'et
        public static QuestionForm From(QuestionAdminResponse question)
        {
            var form = new QuestionForm { Context = question.Context, Explanation = question.Explanation };
            foreach (var option in question.AnswerOptions)
                form.Answers.Add(new AnswerField { Text = option.Context });

            form.CorrectIndex = Math.Max(0, question.AnswerOptions.ToList().FindIndex(o => o.Id == question.CorrectAnswerId));
            return form;
        }

        public bool CanAddAnswer => Answers.Count < MaxAnswers;
        public bool CanRemoveAnswer => Answers.Count > MinAnswers;

        public void AddAnswer()
        {
            if (CanAddAnswer)
                Answers.Add(new AnswerField());
        }

        // Det rigtige svar flytter med, så det stadig peger på samme tekst
        public void RemoveAnswer(int index)
        {
            if (!CanRemoveAnswer)
                return;

            Answers.RemoveAt(index);
            if (index < CorrectIndex)
                CorrectIndex--;
            else if (index == CorrectIndex)
                CorrectIndex = 0;
        }

        // Samme regler som domænet (Question.Update), så fejlen vises før der sendes noget. null = i orden
        public string? Validate()
        {
            if (string.IsNullOrWhiteSpace(Context))
                return "Skriv spørgsmålets tekst.";

            if (Answers.Count < MinAnswers)
                return $"Et spørgsmål skal have mindst {MinAnswers} svarmuligheder.";

            if (Answers.Any(a => string.IsNullOrWhiteSpace(a.Text)))
                return "Udfyld alle svarmuligheder, eller fjern de tomme.";

            if (CorrectIndex < 0 || CorrectIndex >= Answers.Count)
                return "Vælg hvilket svar der er det rigtige.";

            if (string.IsNullOrWhiteSpace(Explanation))
                return "Skriv en kort forklaring, som gæsten ser efter sit svar.";

            if (Explanation.Trim().Length > MaxExplanationLength)
                return $"Forklaringen må højst være {MaxExplanationLength} tegn.";

            // Samme regel som domænet (Question.RevealsAnswer): det rigtige svar som hele ord
            var correctAnswer = Answers[CorrectIndex].Text;
            if (!string.IsNullOrWhiteSpace(correctAnswer)
                && Regex.IsMatch(Explanation, $@"(?<!\w){Regex.Escape(correctAnswer.Trim())}(?!\w)", RegexOptions.IgnoreCase))
                return "Forklaringen må ikke afsløre det rigtige svar. Forklar hvorfor i stedet.";

            return null;
        }

        // Spørgsmålets indhold som én tekst, så siden kan se, om der er ændret noget siden redigeringen startede
        public string Signature() =>
            string.Join("\u001f", new[] { Context.Trim(), Explanation.Trim(), CorrectIndex.ToString() }.Concat(Answers.Select(a => a.Text.Trim())));

        private List<string> AnswerTexts => Answers.Select(a => a.Text.Trim()).ToList();

        public QuestionCreateRequest ToCreateRequest() => new(Context.Trim(), AnswerTexts, CorrectIndex, Explanation.Trim());
        public QuestionUpdateRequest ToUpdateRequest() => new(Context.Trim(), AnswerTexts, CorrectIndex, Explanation.Trim());
    }
}
