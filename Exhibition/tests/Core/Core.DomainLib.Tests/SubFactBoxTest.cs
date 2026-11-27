using Exhibition.SharedKernelLib.Exceptions;

namespace Core.DomainLib.Tests;

using Core.DomainLib.Entities;

// Tester reglerne for SubFactBox. Den oprettes gennem FactBox
public class SubFactBoxTest
{
    //private static FactBox CreateFactBox() => FactBox.Create("Pap", "Tekst");

    //// Sub-faktaboks med både tekst og billede
    //[Fact]
    //public void Create_SubFactBox_With_Text_And_Media()
    //{
    //    var factBox = CreateFactBox();

    //    var subFactBox = factBox.AddSubFactBox("  Pap sorteres for sig  ", "  /media/pap.png  ");

    //    Assert.NotEqual(Guid.Empty, subFactBox.Id);
    //    Assert.Equal("Pap sorteres for sig", subFactBox.Context);
    //    Assert.Equal("/media/pap.png", subFactBox.MediaUrl);
    //    Assert.Single(factBox.SubFactBoxes);
    //}

    //// Kun billede er nok
    //[Fact]
    //public void Create_SubFactBox_With_Only_Media()
    //{
    //    var factBox = CreateFactBox();

    //    var subFactBox = factBox.AddSubFactBox("   ", "/media/pap.png");

    //    Assert.Null(subFactBox.Context);
    //    Assert.Equal("/media/pap.png", subFactBox.MediaUrl);
    //}

    //// Kun tekst er nok
    //[Fact]
    //public void Create_SubFactBox_With_Only_Text()
    //{
    //    var factBox = CreateFactBox();

    //    var subFactBox = factBox.AddSubFactBox("Pap sorteres for sig", null);

    //    Assert.Equal("Pap sorteres for sig", subFactBox.Context);
    //    Assert.Null(subFactBox.MediaUrl);
    //}

    //// En tom sub-faktaboks er ikke tilladt
    //[Theory]
    //[InlineData(null, null)]
    //[InlineData("", "")]
    //[InlineData("   ", "   ")]
    //public void Create_SubFactBox_Without_Text_And_Media_Throws(string? context, string? mediaUrl)
    //{
    //    var factBox = CreateFactBox();

    //    Assert.Throws<DomainException>(() => factBox.AddSubFactBox(context, mediaUrl));
    //    Assert.Empty(factBox.SubFactBoxes);
    //}

    //// Finder den rigtige sub-faktaboks
    //[Fact]
    //public void Get_SubFactBox()
    //{
    //    var factBox = CreateFactBox();
    //    var subFactBox = factBox.AddSubFactBox("Tekst", null);

    //    Assert.Same(subFactBox, factBox.GetSubFactBox(subFactBox.Id));
    //}

    //// Kaster hvis sub-faktaboksen ikke findes
    //[Fact]
    //public void Get_Unknown_SubFactBox_Throws()
    //{
    //    var factBox = CreateFactBox();

    //    Assert.Throws<DomainException>(() => factBox.GetSubFactBox(Guid.NewGuid()));
    //}

    //// Admin kan rette tekst og billede
    //[Fact]
    //public void Update_SubFactBox()
    //{
    //    var factBox = CreateFactBox();
    //    var subFactBox = factBox.AddSubFactBox("Gammel tekst", null);

    //    subFactBox.Update("Ny tekst", "/media/ny.png");

    //    Assert.Equal("Ny tekst", subFactBox.Context);
    //    Assert.Equal("/media/ny.png", subFactBox.MediaUrl);
    //}

    //// En fejlet rettelse beholder den gamle tekst
    //[Fact]
    //public void Update_SubFactBox_To_Empty_Throws_And_Keeps_Old_Text()
    //{
    //    var factBox = CreateFactBox();
    //    var subFactBox = factBox.AddSubFactBox("Gammel tekst", null);

    //    Assert.Throws<DomainException>(() => subFactBox.Update("", ""));
    //    Assert.Equal("Gammel tekst", subFactBox.Context);
    //}

    //// Sub-faktaboks kan fjernes
    //[Fact]
    //public void Remove_SubFactBox()
    //{
    //    var factBox = CreateFactBox();
    //    var subFactBox = factBox.AddSubFactBox("Tekst", null);

    //    factBox.RemoveSubFactBox(subFactBox.Id);

    //    Assert.Empty(factBox.SubFactBoxes);
    //}

    //// Kan ikke fjerne en sub-faktaboks der ikke findes
    //[Fact]
    //public void Remove_Unknown_SubFactBox_Throws()
    //{
    //    var factBox = CreateFactBox();

    //    Assert.Throws<DomainException>(() => factBox.RemoveSubFactBox(Guid.NewGuid()));
    //}
}
