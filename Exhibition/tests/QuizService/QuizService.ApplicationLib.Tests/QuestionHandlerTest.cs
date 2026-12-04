using Exhibition.SharedKernelLib.Exceptions;
using Moq;
using QuizService.ApplicationLib.Handlers;
using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.ApplicationLib.Tests;

// Tester spørgsmål og svarmuligheder. Repositories er mocks
public class QuestionHandlerTest
{
    private readonly Mock<IQuizRepository> quizzes = new();
    private readonly Mock<IQuestionRepository> questions = new();

    // ---------- Spørgsmål: opret ----------

    // Spørgsmålet tilføjes gennem quizzen, og quizzen gemmes
    [Fact]
    public async Task CreateQuestion_Adds_Question_To_Quiz()
    {
        var quiz = TestData.CreateQuiz();
        quizzes.Setup(r => r.GetByIdAsync(quiz.Id)).ReturnsAsync(quiz);
        var handler = new CreateQuestionHandler(quizzes.Object);

        var id = await handler.HandleAsync(new QuestionCreateCommand(quiz.Id, "Hvor skal metal hen?", ["Metal", "Rest"], 0, TestData.Explanation));

        Assert.Equal(3, quiz.Questions.Count);
        Assert.Contains(quiz.Questions, q => q.Id == id && q.Context == "Hvor skal metal hen?");
        quizzes.Verify(r => r.UpdateAsync(quiz), Times.Once);
    }

    // Et spørgsmål med kun 1 svarmulighed afvises
    [Fact]
    public async Task CreateQuestion_Rejects_Too_Few_Answers()
    {
        var quiz = TestData.CreateQuiz();
        quizzes.Setup(r => r.GetByIdAsync(quiz.Id)).ReturnsAsync(quiz);
        var handler = new CreateQuestionHandler(quizzes.Object);

        await Assert.ThrowsAsync<DomainException>(() =>
            handler.HandleAsync(new QuestionCreateCommand(quiz.Id, "Hvor skal metal hen?", ["Metal"], 0, TestData.Explanation)));

        quizzes.Verify(r => r.UpdateAsync(It.IsAny<Quiz>()), Times.Never);
    }

    [Fact]
    public async Task CreateQuestion_Throws_NotFound_When_Quiz_Is_Missing()
    {
        var handler = new CreateQuestionHandler(quizzes.Object);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new QuestionCreateCommand(Guid.NewGuid(), "Spørgsmål", ["A", "B"], 0, TestData.Explanation)));
    }

    // ---------- Spørgsmål: ændr ----------

    [Fact]
    public async Task UpdateQuestion_Changes_Text_And_Saves()
    {
        var question = TestData.CreateQuiz().Questions[0];
        questions.Setup(r => r.GetByIdAsync(question.Id)).ReturnsAsync(question);
        var handler = new UpdateQuestionHandler(questions.Object);

        await handler.HandleAsync(new QuestionUpdateCommand(question.Id, "Hvor skal karton hen?", ["Pap", "Rest", "Plast"], 0,
            "Kartoner sorteres for sig."));

        Assert.Equal("Hvor skal karton hen?", question.Context);
        Assert.Equal("Kartoner sorteres for sig.", question.Explanation);
        Assert.Equal(3, question.AnswerOptions.Count);
        questions.Verify(r => r.UpdateAsync(question), Times.Once);
    }

    [Fact]
    public async Task UpdateQuestion_Throws_NotFound_When_Question_Is_Missing()
    {
        var handler = new UpdateQuestionHandler(questions.Object);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new QuestionUpdateCommand(Guid.NewGuid(), "Spørgsmål", ["A", "B"], 0, TestData.Explanation)));
    }

    // ---------- Spørgsmål: slet ----------

    // Spørgsmålet fjernes fra sin quiz, og quizzen gemmes
    [Fact]
    public async Task DeleteQuestion_Removes_Question_From_Quiz()
    {
        var quiz = TestData.CreateQuizWithThreeQuestions();
        var question = quiz.Questions[2];
        questions.Setup(r => r.GetByIdAsync(question.Id)).ReturnsAsync(question);
        quizzes.Setup(r => r.GetByIdAsync(quiz.Id)).ReturnsAsync(quiz);
        var handler = new DeleteQuestionHandler(questions.Object, quizzes.Object);

        await handler.HandleAsync(new QuestionDeleteCommand(question.Id));

        Assert.Equal(2, quiz.Questions.Count);
        Assert.DoesNotContain(quiz.Questions, q => q.Id == question.Id);
        quizzes.Verify(r => r.UpdateAsync(quiz), Times.Once);
    }

    // En quiz må ikke komme under 2 spørgsmål
    [Fact]
    public async Task DeleteQuestion_Rejects_When_Quiz_Would_Have_Too_Few_Questions()
    {
        var quiz = TestData.CreateQuiz();
        var question = quiz.Questions[0];
        questions.Setup(r => r.GetByIdAsync(question.Id)).ReturnsAsync(question);
        quizzes.Setup(r => r.GetByIdAsync(quiz.Id)).ReturnsAsync(quiz);
        var handler = new DeleteQuestionHandler(questions.Object, quizzes.Object);

        await Assert.ThrowsAsync<DomainException>(() =>
            handler.HandleAsync(new QuestionDeleteCommand(question.Id)));

        Assert.Equal(2, quiz.Questions.Count);
        quizzes.Verify(r => r.UpdateAsync(It.IsAny<Quiz>()), Times.Never);
    }

    [Fact]
    public async Task DeleteQuestion_Throws_NotFound_When_Question_Is_Missing()
    {
        var handler = new DeleteQuestionHandler(questions.Object, quizzes.Object);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new QuestionDeleteCommand(Guid.NewGuid())));
    }

    // ---------- Svarmuligheder ----------

    [Fact]
    public async Task CreateAnswerOption_Adds_Option_And_Saves()
    {
        var question = TestData.CreateQuiz().Questions[0];
        questions.Setup(r => r.GetByIdAsync(question.Id)).ReturnsAsync(question);
        var handler = new CreateAnswerOptionHandler(questions.Object);

        var id = await handler.HandleAsync(new AnswerOptionCreateCommand(question.Id, "Plast"));

        Assert.Contains(question.AnswerOptions, o => o.Id == id && o.Context == "Plast");
        questions.Verify(r => r.UpdateAsync(question), Times.Once);
    }

    [Fact]
    public async Task CreateAnswerOption_Throws_NotFound_When_Question_Is_Missing()
    {
        var handler = new CreateAnswerOptionHandler(questions.Object);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new AnswerOptionCreateCommand(Guid.NewGuid(), "Plast")));
    }

    [Fact]
    public async Task UpdateAnswerOption_Changes_Text_And_Saves()
    {
        var question = TestData.CreateQuiz().Questions[0];
        var optionId = TestData.WrongAnswer(question);
        questions.Setup(r => r.GetByAnswerOptionIdAsync(optionId)).ReturnsAsync(question);
        var handler = new UpdateAnswerOptionHandler(questions.Object);

        await handler.HandleAsync(new AnswerOptionUpdateCommand(optionId, "Restaffald"));

        Assert.Equal("Restaffald", question.AnswerOptions.Single(o => o.Id == optionId).Context);
        questions.Verify(r => r.UpdateAsync(question), Times.Once);
    }

    // En forkert svarmulighed kan slettes, når der er mindst 3
    [Fact]
    public async Task DeleteAnswerOption_Removes_Wrong_Option()
    {
        var question = TestData.CreateQuestionWithThreeAnswers();
        var optionId = TestData.WrongAnswer(question);
        questions.Setup(r => r.GetByAnswerOptionIdAsync(optionId)).ReturnsAsync(question);
        var handler = new DeleteAnswerOptionHandler(questions.Object);

        await handler.HandleAsync(new AnswerOptionDeleteCommand(optionId));

        Assert.Equal(2, question.AnswerOptions.Count);
        questions.Verify(r => r.UpdateAsync(question), Times.Once);
    }

    // Det rigtige svar kan ikke slettes
    [Fact]
    public async Task DeleteAnswerOption_Rejects_Correct_Answer()
    {
        var question = TestData.CreateQuestionWithThreeAnswers();
        var optionId = TestData.CorrectAnswer(question);
        questions.Setup(r => r.GetByAnswerOptionIdAsync(optionId)).ReturnsAsync(question);
        var handler = new DeleteAnswerOptionHandler(questions.Object);

        await Assert.ThrowsAsync<DomainException>(() =>
            handler.HandleAsync(new AnswerOptionDeleteCommand(optionId)));

        questions.Verify(r => r.UpdateAsync(It.IsAny<Question>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAnswerOption_Throws_NotFound_When_Option_Is_Missing()
    {
        var handler = new DeleteAnswerOptionHandler(questions.Object);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new AnswerOptionDeleteCommand(Guid.NewGuid())));
    }
}
