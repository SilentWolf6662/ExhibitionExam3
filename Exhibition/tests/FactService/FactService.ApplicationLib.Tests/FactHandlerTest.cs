using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Handlers;
using FactService.ApplicationLib.Repositories;
using FactService.DomainLib.Entities;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Queries.DTOs;
using FactService.FacadeLib.Queries.Interfaces;
using Moq;

namespace FactService.ApplicationLib.Tests;

// Tester handlers for fakta-knapper og mediebokse. Repositories og queries er mocks
public class FactHandlerTest
{
    private readonly Mock<IFactPageRepository> pages = new();
    private readonly Mock<IFactPageQueries> queries = new();
    private readonly Mock<IMediaBoxRepository> mediaBoxes = new();

    private static readonly Guid ExhibitionId = Guid.NewGuid();

    private FactPage StoredPage(string title)
    {
        var page = FactPage.Create(title, [new NewFactBox("Titel", "Tekst")], []);
        page.LinkToExhibition(ExhibitionId);
        pages.Setup(r => r.GetByIdAsync(page.Id)).ReturnsAsync(page);
        return page;
    }

    // ---------- Fakta-knap ----------

    [Fact]
    public async Task SetButton_Saves_Button()
    {
        var page = StoredPage("Mød Otto");
        queries.Setup(q => q.GetFactPagesByExhibitionIdAsync(ExhibitionId)).ReturnsAsync([]);

        await new SetFactPageButtonHandler(pages.Object, queries.Object)
            .HandleAsync(new SetFactPageButtonCommand(page.Id, ExhibitionId, 1, "Mød Otto"));

        Assert.Equal(1, page.FactPageExhibitions.Single(e => e.ExhibitionId == ExhibitionId).ButtonSlot);
        pages.Verify(r => r.UpdateAsync(page), Times.Once);
    }

    // Har en anden faktaside allerede knappen, mister den den (knappen flyttes)
    [Fact]
    public async Task SetButton_Moves_Button_From_Other_Page()
    {
        var page = StoredPage("Ny side");
        var other = StoredPage("Gammel side");
        other.SetExhibitionButton(ExhibitionId, 1, "Gammel");
        queries.Setup(q => q.GetFactPagesByExhibitionIdAsync(ExhibitionId)).ReturnsAsync(
        [
            new FactPageDto(other.Id, other.Title, [ExhibitionId], [new FactPageButtonDto(ExhibitionId, 1, "Gammel")]),
        ]);

        await new SetFactPageButtonHandler(pages.Object, queries.Object)
            .HandleAsync(new SetFactPageButtonCommand(page.Id, ExhibitionId, 1, "Ny"));

        Assert.Equal(1, page.FactPageExhibitions.Single(e => e.ExhibitionId == ExhibitionId).ButtonSlot);
        Assert.Null(other.FactPageExhibitions.Single(e => e.ExhibitionId == ExhibitionId).ButtonSlot);
        pages.Verify(r => r.UpdateAsync(other), Times.Once);
        pages.Verify(r => r.UpdateAsync(page), Times.Once);
    }

    [Fact]
    public async Task SetButton_Throws_NotFound_When_Page_Is_Missing()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            new SetFactPageButtonHandler(pages.Object, queries.Object)
                .HandleAsync(new SetFactPageButtonCommand(Guid.NewGuid(), ExhibitionId, 1, "Knap")));
    }

    // ---------- Medieboks ----------

    // Sletning fjerner medieboksen fra sin faktaside (fejlen fra mergen fjernede en faktaboks)
    [Fact]
    public async Task DeleteMediaBox_Removes_It_From_The_Page()
    {
        var page = StoredPage("Billeder");
        var media = page.AddMediaBox(new NewMediaBox("Otto", "/ottoOdder/OttoOdderWaving.svg"));
        mediaBoxes.Setup(r => r.GetByIdAsync(media.Id)).ReturnsAsync(media);

        await new DeleteMediaBoxHandler(mediaBoxes.Object, pages.Object)
            .HandleAsync(new MediaBoxDeleteCommand(media.Id));

        Assert.Empty(page.MediaBoxes);
        Assert.Single(page.FactBoxes);
        pages.Verify(r => r.UpdateAsync(page), Times.Once);
    }
}
