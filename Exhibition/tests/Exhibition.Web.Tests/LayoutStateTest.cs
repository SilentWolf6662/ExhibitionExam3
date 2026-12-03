using Exhibition.Web.Services;

namespace Exhibition.Web.Tests;

// Tester den delte tilstand mellem siderne og layoutet (Otto og hans taleboble)
public class LayoutStateTest
{
    [Fact]
    public void Otto_Is_Shown_By_Default()
    {
        var state = new LayoutState();

        Assert.True(state.ShowDecoration);
        Assert.Null(state.OttoMessage);
        Assert.Equal(OttoPose.Standing, state.OttoPose);
    }

    // OttoSay sætter tekst og stilling, og layoutet får besked
    [Fact]
    public void OttoSay_Sets_Message_And_Pose_And_Notifies()
    {
        var state = new LayoutState();
        var notified = 0;
        state.Changed += () => notified++;

        state.OttoSay("Rigtigt!", OttoPose.Waving);

        Assert.Equal("Rigtigt!", state.OttoMessage);
        Assert.Equal(OttoPose.Waving, state.OttoPose);
        Assert.Equal(1, notified);
    }

    // Uden stilling står Otto
    [Fact]
    public void OttoSay_Uses_Standing_As_Default_Pose()
    {
        var state = new LayoutState();
        state.OttoSay("Hej", OttoPose.Walking);

        state.OttoSay("Hej igen");

        Assert.Equal(OttoPose.Standing, state.OttoPose);
    }

    // QuizPage skjuler Otto ved resultatet og viser ham igen bagefter
    [Fact]
    public void SetDecoration_Hides_And_Shows_Otto_And_Notifies()
    {
        var state = new LayoutState();
        var notified = 0;
        state.Changed += () => notified++;

        state.SetDecoration(false);
        Assert.False(state.ShowDecoration);

        state.SetDecoration(true);
        Assert.True(state.ShowDecoration);
        Assert.Equal(2, notified);
    }

    // Baren øverst viser udstillingens titel. Uden titel viser den "Økolariet"
    [Fact]
    public void SetExhibitionTitle_Sets_Title_And_Notifies_Only_On_Change()
    {
        var state = new LayoutState();
        var notified = 0;
        state.Changed += () => notified++;

        Assert.Null(state.ExhibitionTitle);

        state.SetExhibitionTitle("Genbrugsbyen");
        state.SetExhibitionTitle("Genbrugsbyen");

        Assert.Equal("Genbrugsbyen", state.ExhibitionTitle);
        Assert.Equal(1, notified);
    }
}
