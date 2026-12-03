using Exhibition.SharedKernelLib.Exceptions;
using FactService.DomainLib.Entities;

namespace FactService.ApplicationLib.Tests;

// Tester reglerne for faktasider, faktabokse, mediebokse og startsidens fakta-knapper
public class FactPageTest
{
    private static readonly Guid ExhibitionId = Guid.NewGuid();

    private static FactPage Page() =>
        FactPage.Create("Mød Otto", [new NewFactBox("Hej", "Jeg er Otto")], []);

    // ---------- Oprettelse ----------

    // En faktaside skal have mindst én boks (tekst eller billede)
    [Fact]
    public void Create_Rejects_Page_Without_Boxes()
    {
        Assert.Throws<DomainException>(() => FactPage.Create("Tom", [], []));
    }

    [Fact]
    public void Create_Accepts_Page_With_Only_A_Media_Box()
    {
        var page = FactPage.Create("Billeder", [], [new NewMediaBox("Otto", "/ottoOdder/OttoOdderWaving.svg")]);

        Assert.Single(page.MediaBoxes);
        Assert.Equal(page.Id, page.MediaBoxes[0].FactPageId);
    }

    // ---------- Faktaboks ----------

    // Fejlen fra mergen: Update brugte de gamle værdier, så titel og tekst forsvandt
    [Fact]
    public void FactBox_Keeps_The_New_Title_And_Content()
    {
        var box = Page().FactBoxes[0];

        box.Update("  Ny titel ", " Ny tekst ");

        Assert.Equal("Ny titel", box.Title);
        Assert.Equal("Ny tekst", box.Content);
    }

    // Overskrift eller tekst må mangle, men ikke begge
    [Fact]
    public void FactBox_Allows_Only_Text_But_Not_Empty()
    {
        var box = Page().FactBoxes[0];

        box.Update("", "Kun tekst");
        Assert.Null(box.Title);
        Assert.Equal("Kun tekst", box.Content);

        Assert.Throws<DomainException>(() => box.Update(" ", ""));
    }

    // ---------- Medieboks ----------

    // Fejlen fra mergen: sletning af en medieboks fjernede en faktaboks i stedet
    [Fact]
    public void RemoveMediaBox_Removes_Only_The_Media_Box()
    {
        var page = Page();
        var media = page.AddMediaBox(new NewMediaBox("Otto", "/ottoOdder/OttoOdderWaving.svg"));

        page.RemoveMediaBox(media.Id);

        Assert.Empty(page.MediaBoxes);
        Assert.Single(page.FactBoxes);
    }

    // ---------- Fakta-knapper ----------

    [Fact]
    public void SetExhibitionButton_Sets_Slot_And_Trimmed_Text()
    {
        var page = Page();
        page.LinkToExhibition(ExhibitionId);

        page.SetExhibitionButton(ExhibitionId, 1, "  Mød Otto ");

        var link = Assert.Single(page.FactPageExhibitions);
        Assert.Equal(1, link.ButtonSlot);
        Assert.Equal("Mød Otto", link.ButtonText);
        Assert.Equal(1, page.ButtonSlotOn(ExhibitionId));
    }

    // Knappen kan kun sættes på en udstilling, siden er koblet til
    [Fact]
    public void SetExhibitionButton_Requires_Link()
    {
        Assert.Throws<DomainException>(() => Page().SetExhibitionButton(ExhibitionId, 1, "Mød Otto"));
    }

    [Theory]
    [InlineData(0, "Tekst")]
    [InlineData(3, "Tekst")]
    [InlineData(1, "")]
    [InlineData(1, "Denne tekst er alt for lang til en knap på skærmen")]
    public void SetExhibitionButton_Rejects_Invalid_Button(int slot, string text)
    {
        var page = Page();
        page.LinkToExhibition(ExhibitionId);

        Assert.Throws<DomainException>(() => page.SetExhibitionButton(ExhibitionId, slot, text));
    }

    // Ingen knap (null) fjerner knappen igen
    [Fact]
    public void SetExhibitionButton_Null_Removes_Button()
    {
        var page = Page();
        page.LinkToExhibition(ExhibitionId);
        page.SetExhibitionButton(ExhibitionId, 2, "Knap");

        page.SetExhibitionButton(ExhibitionId, null, null);

        Assert.Null(page.ButtonSlotOn(ExhibitionId));
        Assert.Null(page.FactPageExhibitions[0].ButtonText);
    }
}
