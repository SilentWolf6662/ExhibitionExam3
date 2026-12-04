using Exhibition.Web.Pages.Admin.Components;

namespace Exhibition.Web.Tests;

// Tester formularen til en replik på admin-siden "Hvad sker der med...?"
public class JourneyLineFormTest
{
    private static JourneyLineForm Question(int correctAnswer, params string[] answers)
    {
        var form = new JourneyLineForm { Text = "Hvad tror du?", Emoji = "❓", CorrectAnswer = correctAnswer };
        form.Answers.AddRange(answers.Select(a => new JourneyLineForm.AnswerField { Text = a }));
        return form;
    }

    // Slettes et svar før det rigtige, skal det rigtige svar stadig være det samme svar
    [Fact]
    public void RemoveAnswer_Before_The_Correct_One_Keeps_The_Same_Correct_Answer()
    {
        var form = Question(correctAnswer: 2, "A", "B", "C");

        form.RemoveAnswer(form.Answers[0]);

        Assert.Equal("C", form.Answers[form.CorrectAnswer].Text);
    }

    [Fact]
    public void RemoveAnswer_Of_The_Correct_One_Selects_The_First()
    {
        var form = Question(correctAnswer: 1, "A", "B", "C");

        form.RemoveAnswer(form.Answers[1]);

        Assert.Equal(0, form.CorrectAnswer);
    }

    // Et spørgsmål har altid mindst to svar
    [Fact]
    public void RemoveAnswer_Keeps_At_Least_Two_Answers()
    {
        var form = Question(correctAnswer: 0, "A", "B");

        form.RemoveAnswer(form.Answers[1]);

        Assert.Equal(JourneyLineForm.MinAnswers, form.Answers.Count);
    }

    [Fact]
    public void ToggleQuestion_Back_To_Plain_Line_Sends_No_Answers()
    {
        var form = Question(correctAnswer: 1, "A", "B");
        form.Explanation = "Fordi";

        form.ToggleQuestion();
        var content = form.ToContent();

        Assert.Null(content.Answers);
        Assert.Null(content.Explanation);
        Assert.Equal(0, content.CorrectAnswer);
    }
}
