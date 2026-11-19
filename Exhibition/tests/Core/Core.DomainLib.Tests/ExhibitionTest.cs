using Exhibition.SharedKernelLib.Exceptions;
using System.Collections.ObjectModel;

namespace Core.DomainLib.Tests;

// Inde i namespacet, så klassen Exhibition findes før namespacet Exhibition
using Core.DomainLib.Entities;

// Tester reglerne for Exhibition
public class ExhibitionTest
{
    // Gyldig udstilling får Id, og tekst trimmes
    [Fact]
    public void Create_Exhibition()
    {
        var exhibition = Exhibition.Create("  Affald og genbrug  ", "  Lær om sortering  ");

        Assert.NotEqual(Guid.Empty, exhibition.Id);
        Assert.Equal("Affald og genbrug", exhibition.Title);
        Assert.Equal("Lær om sortering", exhibition.Description);
        Assert.Empty(exhibition.FactBoxes);
    }

    // Beskrivelse er valgfri
    [Fact]
    public void Create_Exhibition_Without_Description_Is_Empty()
    {
        var exhibition = Exhibition.Create("Affald og genbrug");

        Assert.Equal(string.Empty, exhibition.Description);
    }

    // Titel er påkrævet
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_Exhibition_Without_Title_Throws(string? title)
    {
        Assert.Throws<DomainException>(() => Exhibition.Create(title!));
    }

    // Admin kan rette titel og beskrivelse
    [Fact]
    public void Update_Exhibition()
    {
        var exhibition = Exhibition.Create("Affald");

        exhibition.Update("Genbrug", "Ny beskrivelse");

        Assert.Equal("Genbrug", exhibition.Title);
        Assert.Equal("Ny beskrivelse", exhibition.Description);
    }

    // En fejlet rettelse beholder den gamle titel
    [Fact]
    public void Update_Exhibition_Without_Title_Throws_And_Keeps_Old_Title()
    {
        var exhibition = Exhibition.Create("Affald");

        Assert.Throws<DomainException>(() => exhibition.Update("", "Ny beskrivelse"));
        Assert.Equal("Affald", exhibition.Title);
    }

    // Hver udstilling får sit eget Id
    [Fact]
    public void Exhibitions_Get_Different_Ids()
    {
        var first = Exhibition.Create("Affald");
        var second = Exhibition.Create("Affald");

        Assert.NotEqual(first.Id, second.Id);
    }

    // Listen er read-only, så faktabokse kun ændres gennem udstillingen
    [Fact]
    public void FactBoxes_Cannot_Be_Changed_From_Outside()
    {
        var exhibition = Exhibition.Create("Affald");

        Assert.IsType<ReadOnlyCollection<FactBox>>(exhibition.FactBoxes);
    }
}
