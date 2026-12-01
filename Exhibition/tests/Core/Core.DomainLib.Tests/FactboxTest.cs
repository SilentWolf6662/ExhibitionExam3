using Exhibition.SharedKernelLib.Exceptions;

namespace Core.DomainLib.Tests;

// Inde i namespacet, så klassen Exhibition findes før namespacet Exhibition
using Core.DomainLib.Entities;

// Tester reglerne for FactBox. Den oprettes selv via FactBox.Create
public class FactboxTest
{
    //// Gyldig faktaboks får Id og ingen sub-faktabokse
    //[Fact]
    //public void Create_FactBox()
    //{
    //    var factBox = FactBox.Create("Pap", "Pap kan genanvendes op til 7 gange");

    //    Assert.NotNull(factBox);
    //    Assert.NotEqual(Guid.Empty, factBox.Id);
    //    Assert.Empty(factBox.SubFactBoxes);
    //}

    //// Mellemrum fjernes fra titel og tekst
    //[Fact]
    //public void Create_FactBox_Trims_Text()
    //{
    //    var factBox = FactBox.Create("  Pap  ", "  Kan genanvendes  ");

    //    Assert.Equal("Pap", factBox.Title);
    //    Assert.Equal("Kan genanvendes", factBox.Content);
    //}

    //// Både titel og tekst er påkrævet
    //[Theory]
    //[InlineData("", "Tekst")]
    //[InlineData("Titel", "")]
    //[InlineData("   ", "Tekst")]
    //[InlineData("Titel", "   ")]
    //public void Create_FactBox_Without_Title_Or_Content_Throws(string title, string content)
    //{
    //    Assert.Throws<DomainException>(() => FactBox.Create(title, content));
    //}

    //// Hver faktaboks får sit eget Id
    //[Fact]
    //public void FactBoxes_Get_Different_Ids()
    //{
    //    var first = FactBox.Create("Pap", "Tekst");
    //    var second = FactBox.Create("Pap", "Tekst");

    //    Assert.NotEqual(first.Id, second.Id);
    //}

    //// Admin kan rette teksten online
    //[Fact]
    //public void Update_FactBox()
    //{
    //    var factBox = FactBox.Create("Pap", "Gammel tekst");

    //    factBox.Update("Karton", "Ny tekst");

    //    Assert.Equal("Karton", factBox.Title);
    //    Assert.Equal("Ny tekst", factBox.Content);
    //}

    //// En fejlet rettelse beholder den gamle tekst
    //[Fact]
    //public void Update_FactBox_Without_Content_Throws_And_Keeps_Old_Text()
    //{
    //    var factBox = FactBox.Create("Pap", "Gammel tekst");

    //    Assert.Throws<DomainException>(() => factBox.Update("Pap", ""));
    //    Assert.Equal("Gammel tekst", factBox.Content);
    //}

    //// Kaster hvis faktaboksen ikke findes i udstillingen
    //[Fact]
    //public void Get_Unknown_FactBox_Throws()
    //{
    //    var exhibition = Exhibition.Create("Affald og genbrug");

    //    Assert.Throws<DomainException>(() => exhibition.GetFactBox(Guid.NewGuid()));
    //}
}
