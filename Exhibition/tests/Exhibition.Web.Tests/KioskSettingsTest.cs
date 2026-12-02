namespace Exhibition.Web.Tests;

// Tester skift af skærmens udstilling fra admin-siden
public class KioskSettingsTest
{
    private static readonly Guid Default = Guid.NewGuid();

    private static KioskSettings Create() => new(Default, 90, 15, 0);

    [Fact]
    public void Uses_Default_Exhibition_From_Config()
    {
        var kiosk = Create();

        Assert.Equal(Default, kiosk.ExhibitionId);
        Assert.False(kiosk.IsChangedOnThisScreen);
        Assert.Equal($"/exhibition/{Default}", kiosk.ExhibitionUrl);
    }

    // Valgt på admin-siden: startsiden peger på den nye udstilling med titlen i URL'en
    [Fact]
    public void UseExhibition_Changes_Exhibition_And_Url()
    {
        var kiosk = Create();
        var other = Guid.NewGuid();

        kiosk.UseExhibition(other, "genbrugsbyen");

        Assert.Equal(other, kiosk.ExhibitionId);
        Assert.True(kiosk.IsChangedOnThisScreen);
        Assert.Equal("/exhibition/genbrugsbyen", kiosk.ExhibitionUrl);
    }

    // Den gamle udstillings titel må ikke blive hængende i URL'en
    [Fact]
    public void UseExhibition_Without_Slug_Uses_Id_In_Url()
    {
        var kiosk = Create();
        kiosk.ExhibitionSlug = "gammel-titel";
        var other = Guid.NewGuid();

        kiosk.UseExhibition(other);

        Assert.Equal($"/exhibition/{other}", kiosk.ExhibitionUrl);
    }

    [Fact]
    public void Back_To_Default_Is_Not_Changed()
    {
        var kiosk = Create();
        kiosk.UseExhibition(Guid.NewGuid());

        kiosk.UseExhibition(kiosk.DefaultExhibitionId);

        Assert.False(kiosk.IsChangedOnThisScreen);
    }
}
