using Exhibition.SharedKernelLib.Exceptions;
using FactService.DomainLib.Entities;

namespace FactService.ApplicationLib.Tests;

// Tester reglerne for indholdet på de faste sider (Affaldshierarki og "Hvad sker der med...?")
public class PageContentTest
{
    private static WasteStep Step(string color = "#19763f", string pose = "Waving") =>
        new("Forebyggelse", "🌱", color, "Undgå affald.", "Brug en drikkedunk.", "Det bedste affald er intet affald.", pose, false);

    private static JourneyLine Line() => new("Hej!", "🥫", "Waving", false, null, 0, null);

    private static JourneyLine Question(IReadOnlyList<string> answers, int correct, string? explanation = "Fordi.") =>
        new("Hvad tror du?", "❓", "Standing", false, answers, correct, explanation);

    // ---------- Affaldshierarki ----------

    [Fact]
    public void WasteHierarchy_Needs_Exactly_Five_Steps()
    {
        var content = PageContent.Create(PageContent.WasteHierarchyKey);

        Assert.Throws<DomainException>(() => content.SetWasteHierarchy([Step(), Step(), Step(), Step()]));

        content.SetWasteHierarchy([Step(), Step(), Step(), Step(), Step()]);
        Assert.Contains("Forebyggelse", content.Json);
    }

    // Farven bruges direkte i sidens CSS, så kun "#rrggbb" er tilladt
    [Theory]
    [InlineData("red")]
    [InlineData("#123")]
    [InlineData("#12345g")]
    [InlineData("#123456; background: url(x)")]
    public void WasteStep_Rejects_Invalid_Color(string color)
    {
        Assert.Throws<DomainException>(() => Step(color: color));
    }

    [Fact]
    public void WasteStep_Rejects_Unknown_Pose_And_Normalizes_Casing()
    {
        Assert.Throws<DomainException>(() => Step(pose: "Dancing"));
        Assert.Equal("Waving", Step(pose: "waving").Pose);
    }

    // Indholdet kan ikke gemmes på den forkerte side
    [Fact]
    public void Content_Must_Match_The_Page()
    {
        var content = PageContent.Create(PageContent.MaterialJourneysKey);

        Assert.Throws<DomainException>(() => content.SetWasteHierarchy([Step(), Step(), Step(), Step(), Step()]));
    }

    [Fact]
    public void Create_Rejects_Unknown_Page()
    {
        Assert.Throws<DomainException>(() => PageContent.Create("ukendt-side"));
    }

    // ---------- Hvad sker der med...? ----------

    [Fact]
    public void Journey_Needs_At_Least_One_Line()
    {
        Assert.Throws<DomainException>(() => new MaterialJourney("Dåsen", "🥫", []));
    }

    [Fact]
    public void Journeys_Must_Have_Different_Names()
    {
        var content = PageContent.Create(PageContent.MaterialJourneysKey);

        Assert.Throws<DomainException>(() => content.SetMaterialJourneys(
            [new MaterialJourney("Dåsen", "🥫", [Line()]), new MaterialJourney(" dåsen ", "🥫", [Line()])]));
    }

    [Fact]
    public void Question_Needs_Two_To_Four_Answers()
    {
        Assert.Throws<DomainException>(() => Question(["🧲 En magnet"], 0));
        Assert.Throws<DomainException>(() => Question(["a", "b", "c", "d", "e"], 0));
    }

    [Fact]
    public void Question_Needs_A_Valid_Correct_Answer_And_Explanation()
    {
        Assert.Throws<DomainException>(() => Question(["🧲 En magnet", "🤖 En robot"], 2));
        Assert.Throws<DomainException>(() => Question(["🧲 En magnet", "🤖 En robot"], 0, explanation: " "));

        var question = Question(["🧲 En magnet", "🤖 En robot"], 1);
        Assert.Equal(1, question.CorrectAnswer);
    }

    // En almindelig replik gemmer ikke en forklaring eller et rigtigt svar, den ikke bruger
    [Fact]
    public void Plain_Line_Has_No_Question_Parts()
    {
        var line = new JourneyLine("Hej!", "🥫", "Waving", true, [], 3, "Ignoreres");

        Assert.Null(line.Answers);
        Assert.Equal(0, line.CorrectAnswer);
        Assert.Null(line.Explanation);
    }

    // ---------- Kladde ----------

    private static WasteStep[] FiveSteps(string title = "Forebyggelse") =>
        [.. Enumerable.Range(0, 5).Select(_ => new WasteStep(title, "🌱", "#19763f", "Undgå affald.", "Drikkedunk.", "Tip.", "Waving", false))];

    // En kladde ændrer ikke det, skærmene viser
    [Fact]
    public void Draft_Does_Not_Change_The_Published_Content()
    {
        var content = PageContent.Create(PageContent.WasteHierarchyKey);
        content.SetWasteHierarchy(FiveSteps("Udgivet"));

        content.SetWasteHierarchy(FiveSteps("Kladde"), asDraft: true);

        Assert.Contains("Udgivet", content.Json);
        Assert.Contains("Kladde", content.DraftJson);
    }

    // En side kan have en kladde uden at noget er udgivet, så skærmene viser standard-indholdet imens
    [Fact]
    public void Draft_Can_Exist_Without_Published_Content()
    {
        var content = PageContent.Create(PageContent.WasteHierarchyKey);

        content.SetWasteHierarchy(FiveSteps(), asDraft: true);

        Assert.Null(content.Json);
        Assert.True(content.HasDraft);
    }

    // Udgivelse erstatter det udgivne, og kladden er brugt op
    [Fact]
    public void Publish_Removes_The_Draft()
    {
        var content = PageContent.Create(PageContent.WasteHierarchyKey);
        content.SetWasteHierarchy(FiveSteps("Kladde"), asDraft: true);

        content.SetWasteHierarchy(FiveSteps("Ny"));

        Assert.Contains("Ny", content.Json);
        Assert.False(content.HasDraft);
    }

    // En kladde skal følge de samme regler som det udgivne
    [Fact]
    public void Draft_Follows_The_Same_Rules()
    {
        var content = PageContent.Create(PageContent.WasteHierarchyKey);

        Assert.Throws<DomainException>(() => content.SetWasteHierarchy([Step()], asDraft: true));
    }

    [Fact]
    public void Discard_Draft_Keeps_Published_And_Rejects_Missing_Draft()
    {
        var content = PageContent.Create(PageContent.WasteHierarchyKey);
        content.SetWasteHierarchy(FiveSteps("Udgivet"));
        Assert.Throws<DomainException>(content.DiscardDraft);

        content.SetWasteHierarchy(FiveSteps("Kladde"), asDraft: true);
        content.DiscardDraft();

        Assert.False(content.HasDraft);
        Assert.Contains("Udgivet", content.Json);
        Assert.False(content.IsEmpty);
    }
}
