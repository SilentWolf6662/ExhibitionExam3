using Exhibition.ContractsLib.Content;

namespace Exhibition.Web.Pages.Admin.Components
{
    // Én replik i Ottos historie, mens den rettes på admin-siden. Har den svar, er den et gættespørgsmål.
    // Gemmes som JourneyLineContent
    public class JourneyLineForm
    {
        public const int MinAnswers = 2;
        public const int MaxAnswers = 4;

        // Kun til siden (@key og navnet på radioknapperne). Gemmes ikke
        public Guid Id { get; } = Guid.NewGuid();

        public string Text { get; set; } = "";
        public string Emoji { get; set; } = "";
        public string Pose { get; set; } = "Standing";
        public bool Mirrored { get; set; }

        public List<AnswerField> Answers { get; } = [];
        public int CorrectAnswer { get; set; }
        public string Explanation { get; set; } = "";

        public bool IsQuestion => Answers.Count > 0;

        // Et svar er et objekt (ikke en string), så det kan bindes til et tekstfelt i en løkke
        public class AnswerField
        {
            public string Text { get; set; } = "";
        }

        public static JourneyLineForm From(JourneyLineContent content)
        {
            var form = new JourneyLineForm
            {
                Text = content.Text,
                Emoji = content.Emoji,
                Pose = content.Pose,
                Mirrored = content.Mirrored,
                CorrectAnswer = content.CorrectAnswer,
                Explanation = content.Explanation ?? "",
            };
            form.Answers.AddRange((content.Answers ?? []).Select(a => new AnswerField { Text = a }));
            return form;
        }

        // Gør replikken til et spørgsmål med to tomme svar, eller tilbage til en almindelig replik
        public void ToggleQuestion()
        {
            if (IsQuestion)
            {
                Answers.Clear();
                CorrectAnswer = 0;
                Explanation = "";
                return;
            }

            Answers.Add(new AnswerField());
            Answers.Add(new AnswerField());
        }

        public void AddAnswer()
        {
            if (Answers.Count < MaxAnswers)
                Answers.Add(new AnswerField());
        }

        // Det rigtige svar peger stadig på samme svar, eller på det første, hvis det var det, der blev slettet
        public void RemoveAnswer(AnswerField answer)
        {
            var index = Answers.IndexOf(answer);
            if (index < 0 || Answers.Count <= MinAnswers)
                return;

            Answers.RemoveAt(index);

            if (index == CorrectAnswer)
                CorrectAnswer = 0;
            else if (index < CorrectAnswer)
                CorrectAnswer--;
        }

        // En almindelig replik sendes uden svar og forklaring
        public JourneyLineContent ToContent() =>
            IsQuestion
                ? new(Text, Emoji, Pose, Mirrored, Answers.Select(a => a.Text).ToList(), CorrectAnswer, Explanation)
                : new(Text, Emoji, Pose, Mirrored, null, 0, null);
    }
}
