using Exhibition.ContractsLib.Responses;
using Exhibition.Web.Pages.Admin.Components;
using Microsoft.Extensions.DependencyInjection;
using Radzen;

namespace Exhibition.Web.Tests;

// Tester kortet, hvor admin udgiver en faktaside eller quiz, kasserer ændringer eller gør den til kladde igen
public class PublishCardTest : BunitContext
{
    public PublishCardTest()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddScoped<NotificationService>();
        Services.AddScoped<DialogService>();
    }

    private IRenderedComponent<PublishCard> RenderCard(DraftStatusResponse status, List<bool> calls) =>
        Render<PublishCard>(p => p
            .Add(c => c.Noun, "quizzen")
            .Add(c => c.LoadStatus, () => Task.FromResult(status))
            .Add(c => c.OnChange, publish => { calls.Add(publish); return Task.CompletedTask; })
            .Add(c => c.OnDiscard, () => Task.CompletedTask));

    [Fact]
    public void Draft_Shows_Kladde_And_Publish_Button()
    {
        var calls = new List<bool>();
        var cut = RenderCard(new DraftStatusResponse(false, false), calls);

        Assert.Equal("Kladde", cut.Find(".tag").TextContent);
        cut.Find("button").Click();

        Assert.Equal([true], calls);
    }

    [Fact]
    public void Published_Shows_Udgivet_And_Unpublish_Button()
    {
        var calls = new List<bool>();
        var cut = RenderCard(new DraftStatusResponse(true, false), calls);

        Assert.Equal("Udgivet", cut.Find(".tag").TextContent);
        cut.Find("button").Click();

        Assert.Equal([false], calls);
    }

    // Rettelser efter udgivelse: gæsterne ser den gamle udgave, og admin kan udgive eller kassere
    [Fact]
    public void Unpublished_Changes_Show_Publish_Discard_And_Unpublish()
    {
        var cut = RenderCard(new DraftStatusResponse(true, true), []);

        Assert.Equal("Ikke udgivne ændringer", cut.Find(".tag").TextContent);
        var buttons = cut.FindAll("button").Select(b => b.TextContent.Trim()).ToList();
        Assert.Contains(buttons, b => b.Contains("Udgiv ændringerne"));
        Assert.Contains(buttons, b => b.Contains("Kassér ændringerne"));
        Assert.Contains(buttons, b => b.Contains("Afpublicér"));
    }
}
