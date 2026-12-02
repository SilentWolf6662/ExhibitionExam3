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

    // ---------- Farvetema ----------

    // En ny udstilling får standard-temaet
    [Fact]
    public void New_Exhibition_Has_Default_Theme()
    {
        var exhibition = Exhibition.Create("Affaldets rejse");

        Assert.Equal(Exhibition.DefaultTheme, exhibition.Theme);
    }

    // Temaet gemmes med små bogstaver, og tomt betyder standard
    [Theory]
    [InlineData("Hav", "hav")]
    [InlineData("  solnedgang ", "solnedgang")]
    [InlineData("", "skov")]
    [InlineData(null, "skov")]
    public void ChangeTheme_Normalizes_Value(string? theme, string expected)
    {
        var exhibition = Exhibition.Create("Affaldets rejse");

        exhibition.ChangeTheme(theme);

        Assert.Equal(expected, exhibition.Theme);
    }

    // Navnet bruges som nøgle, så kun bogstaver, tal og bindestreg (og ikke for langt)
    [Theory]
    [InlineData("rød<script>")]
    [InlineData("blå")]
    [InlineData("et-alt-for-langt-tema-navn-der-ikke-maa-bruges")]
    public void ChangeTheme_Rejects_Invalid_Value(string theme)
    {
        var exhibition = Exhibition.Create("Affaldets rejse");

        Assert.Throws<DomainException>(() => exhibition.ChangeTheme(theme));
        Assert.Equal(Exhibition.DefaultTheme, exhibition.Theme);
    }
}
