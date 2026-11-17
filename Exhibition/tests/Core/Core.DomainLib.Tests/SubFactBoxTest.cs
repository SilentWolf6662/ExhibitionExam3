using Exhibition.SharedKernelLib.Exceptions;

namespace Core.DomainLib.Tests;

// Inde i namespacet, så klassen Exhibition findes før namespacet Exhibition
using Core.DomainLib.Entities;

// Tester reglerne for SubFactBox. Den oprettes gennem Exhibition
public class SubFactBoxTest
{
    private static (Exhibition Exhibition, FactBox FactBox) CreateFactBox()
    {
        var exhibition = new Exhibition("Affald og genbrug");
        var factBox = exhibition.AddFactBox("Pap", "Tekst");
        return (exhibition, factBox);
    }

    // Sub-faktaboks med både tekst og billede
    [Fact]
    public void Create_SubFactBox_With_Text_And_Media()
    {
        var (exhibition, factBox) = CreateFactBox();

        var subFactBox = exhibition.AddSubFactBox(factBox.Id, "  Pap sorteres for sig  ", "  /media/pap.png  ");

        Assert.NotEqual(Guid.Empty, subFactBox.Id);
        Assert.Equal("Pap sorteres for sig", subFactBox.Context);
        Assert.Equal("/media/pap.png", subFactBox.MediaUrl);
        Assert.Single(factBox.SubFactBoxes);
    }

    // Kun billede er nok
    [Fact]
    public void Create_SubFactBox_With_Only_Media()
    {
        var (exhibition, factBox) = CreateFactBox();

        var subFactBox = exhibition.AddSubFactBox(factBox.Id, "   ", "/media/pap.png");

        Assert.Null(subFactBox.Context);
        Assert.Equal("/media/pap.png", subFactBox.MediaUrl);
    }

    // Kun tekst er nok
    [Fact]
    public void Create_SubFactBox_With_Only_Text()
    {
        var (exhibition, factBox) = CreateFactBox();

        var subFactBox = exhibition.AddSubFactBox(factBox.Id, "Pap sorteres for sig", null);

        Assert.Equal("Pap sorteres for sig", subFactBox.Context);
        Assert.Null(subFactBox.MediaUrl);
    }

    // En tom sub-faktaboks er ikke tilladt
    [Theory]
    [InlineData(null, null)]
    [InlineData("", "")]
    [InlineData("   ", "   ")]
    public void Create_SubFactBox_Without_Text_And_Media_Throws(string? context, string? mediaUrl)
    {
        var (exhibition, factBox) = CreateFactBox();

        Assert.Throws<DomainException>(() => exhibition.AddSubFactBox(factBox.Id, context, mediaUrl));
        Assert.Empty(factBox.SubFactBoxes);
    }

    // Faktaboksen skal findes
    [Fact]
    public void Create_SubFactBox_On_Unknown_FactBox_Throws()
    {
        var (exhibition, _) = CreateFactBox();

        Assert.Throws<DomainException>(() => exhibition.AddSubFactBox(Guid.NewGuid(), "Tekst", null));
    }

    // Admin kan rette tekst og billede
    [Fact]
    public void Update_SubFactBox()
    {
        var (exhibition, factBox) = CreateFactBox();
        var subFactBox = exhibition.AddSubFactBox(factBox.Id, "Gammel tekst", null);

        exhibition.UpdateSubFactBox(factBox.Id, subFactBox.Id, "Ny tekst", "/media/ny.png");

        Assert.Equal("Ny tekst", subFactBox.Context);
        Assert.Equal("/media/ny.png", subFactBox.MediaUrl);
    }

    // En fejlet rettelse beholder den gamle tekst
    [Fact]
    public void Update_SubFactBox_To_Empty_Throws_And_Keeps_Old_Text()
    {
        var (exhibition, factBox) = CreateFactBox();
        var subFactBox = exhibition.AddSubFactBox(factBox.Id, "Gammel tekst", null);

        Assert.Throws<DomainException>(() => exhibition.UpdateSubFactBox(factBox.Id, subFactBox.Id, "", ""));
        Assert.Equal("Gammel tekst", subFactBox.Context);
    }

    // Kan ikke rette en sub-faktaboks der ikke findes
    [Fact]
    public void Update_Unknown_SubFactBox_Throws()
    {
        var (exhibition, factBox) = CreateFactBox();

        Assert.Throws<DomainException>(() => exhibition.UpdateSubFactBox(factBox.Id, Guid.NewGuid(), "Tekst", null));
    }

    // Sub-faktaboks kan fjernes
    [Fact]
    public void Remove_SubFactBox()
    {
        var (exhibition, factBox) = CreateFactBox();
        var subFactBox = exhibition.AddSubFactBox(factBox.Id, "Tekst", null);

        exhibition.RemoveSubFactBox(factBox.Id, subFactBox.Id);

        Assert.Empty(factBox.SubFactBoxes);
    }

    // Kan ikke fjerne en sub-faktaboks der ikke findes
    [Fact]
    public void Remove_Unknown_SubFactBox_Throws()
    {
        var (exhibition, factBox) = CreateFactBox();

        Assert.Throws<DomainException>(() => exhibition.RemoveSubFactBox(factBox.Id, Guid.NewGuid()));
    }
}
