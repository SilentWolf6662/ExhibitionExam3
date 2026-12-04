using Exhibition.ContractsLib.Responses;
using Exhibition.Web.Pages.Admin.Components;

namespace Exhibition.Web.Tests;

// Tester at admin-formularen kræver og sender forklaringen, ligesom domænet
public class QuestionFormTest
{
    private static QuestionForm ValidForm()
    {
        var form = QuestionForm.Empty();
        form.Context = "Hvor skal pap hen?";
        form.Answers[0].Text = "Pap";
        form.Answers[1].Text = "Rest";
        form.Explanation = "Det kan genanvendes, hvis det er rent og tørt.";
        return form;
    }

    [Fact]
    public void Valid_Form_Has_No_Error()
    {
        Assert.Null(ValidForm().Validate());
    }

    [Fact]
    public void Missing_Explanation_Gives_Error()
    {
        var form = ValidForm();
        form.Explanation = "  ";

        Assert.NotNull(form.Validate());
    }

    [Fact]
    public void Too_Long_Explanation_Gives_Error()
    {
        var form = ValidForm();
        form.Explanation = new string('a', QuestionForm.MaxExplanationLength + 1);

        Assert.NotNull(form.Validate());
    }

    // Samme regel som domænet: det rigtige svar må ikke stå i forklaringen
    [Fact]
    public void Explanation_Revealing_Correct_Answer_Gives_Error()
    {
        var form = ValidForm();
        form.Explanation = "Den skal i pap.";

        Assert.NotNull(form.Validate());
    }

    [Fact]
    public void Explanation_Is_Trimmed_In_Request()
    {
        var form = ValidForm();
        form.Explanation = "  Det kan genanvendes, hvis det er rent og tørt.  ";

        Assert.Equal("Det kan genanvendes, hvis det er rent og tørt.", form.ToCreateRequest().Explanation);
        Assert.Equal("Det kan genanvendes, hvis det er rent og tørt.", form.ToUpdateRequest().Explanation);
    }

    // Et eksisterende spørgsmål fra API'et fylder forklaringen ud, så den kan rettes
    [Fact]
    public void From_Response_Keeps_Explanation()
    {
        var questionId = Guid.NewGuid();
        var pap = new AnswerOptionResponse(Guid.NewGuid(), questionId, "Pap");
        var rest = new AnswerOptionResponse(Guid.NewGuid(), questionId, "Rest");
        var response = new QuestionAdminResponse(questionId, "Hvor skal pap hen?", "Det kan genanvendes.", pap.Id, [pap, rest]);

        var form = QuestionForm.From(response);

        Assert.Equal("Det kan genanvendes.", form.Explanation);
    }
}
