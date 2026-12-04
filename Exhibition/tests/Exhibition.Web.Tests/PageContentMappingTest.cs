using Exhibition.ContractsLib.Content;
using Exhibition.Web.Services;

namespace Exhibition.Web.Tests;

// Tester oversættelsen mellem API'ets indhold og de faste siders egne typer
public class PageContentMappingTest
{
    // Standard-indholdet skal kunne sendes til API'et og tilbage uden at ændre sig
    [Fact]
    public void Default_Steps_Survive_A_Round_Trip()
    {
        var roundTrip = WasteSteps.Defaults.Select(s => s.ToContent().ToStep()).ToList();

        Assert.Equal(WasteSteps.Defaults, roundTrip);
    }

    [Fact]
    public void Default_Journeys_Survive_A_Round_Trip()
    {
        foreach (var journey in MaterialJourneys.Defaults)
        {
            var roundTrip = journey.ToContent().ToJourney();

            Assert.Equal(journey.Name, roundTrip.Name);
            Assert.Equal(journey.Lines.Count, roundTrip.Lines.Count);
            Assert.Equal(journey.Lines.Select(l => l.Answers?.Length ?? 0), roundTrip.Lines.Select(l => l.Answers?.Length ?? 0));
            Assert.Equal(journey.Lines.Select(l => l.CorrectAnswer), roundTrip.Lines.Select(l => l.CorrectAnswer));
        }
    }

    // Ukendt stilling (fx fra ældre data) må ikke vælte siden: Otto står bare
    [Theory]
    [InlineData("Dancing")]
    [InlineData("")]
    [InlineData(null)]
    public void Unknown_Pose_Falls_Back_To_Standing(string? pose)
    {
        Assert.Equal(OttoPose.Standing, PageContentMapping.ToPose(pose));
    }

    [Fact]
    public void Pose_Is_Read_Regardless_Of_Casing()
    {
        Assert.Equal(OttoPose.Waving, PageContentMapping.ToPose("waving"));
    }

    // En almindelig replik har ingen svar, så siden ikke viser den som et spørgsmål
    [Fact]
    public void Line_Without_Answers_Is_Not_A_Question()
    {
        var line = new JourneyLineContent("Hej!", "🥫", "Waving", false, [], 0, null).ToLine();

        Assert.False(line.IsQuestion);
    }
}
