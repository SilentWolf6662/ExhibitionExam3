using Bunit.TestDoubles;
using Exhibition.Web.Services;
using Microsoft.AspNetCore.Components;

namespace Exhibition.Web.Tests;

// Tester "Se som gæst" og "Tilbage til admin": man kommer tilbage til præcis den admin-side, man kom fra
public class AdminPreviewTest : BunitContext
{
    private readonly NavigationManager navigation;
    private readonly AdminPreview preview;

    public AdminPreviewTest()
    {
        navigation = Services.GetRequiredService<NavigationManager>();
        preview = new AdminPreview(navigation);
    }

    [Fact]
    public void Open_Remembers_Admin_Page_And_Goes_To_Guest_Page()
    {
        navigation.NavigateTo("admin/udstillinger/123");

        preview.Open("exhibition/genbrugsbyen?preview=true");

        Assert.True(preview.IsActive);
        Assert.Equal("admin/udstillinger/123", preview.ReturnUrl);
        Assert.EndsWith("/exhibition/genbrugsbyen?preview=true", navigation.Uri);
    }

    // Også efter man har klikket rundt som gæst (fx videre til quizzen)
    [Fact]
    public void Return_Goes_Back_To_Admin_Page_And_Stops()
    {
        navigation.NavigateTo("admin/fakta/42");
        preview.Open("fakta/moed-otto");
        navigation.NavigateTo("quiz/affaldsquiz");

        preview.Return();

        Assert.False(preview.IsActive);
        Assert.EndsWith("/admin/fakta/42", navigation.Uri);
    }

    [Fact]
    public void Changed_Is_Raised_So_The_Bar_Updates()
    {
        var changes = 0;
        preview.Changed += () => changes++;

        preview.Open("fakta/x");
        preview.Stop();

        Assert.Equal(2, changes);
    }
}
