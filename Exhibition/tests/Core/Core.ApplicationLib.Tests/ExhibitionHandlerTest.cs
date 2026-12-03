using Core.ApplicationLib.Handlers;
using Core.ApplicationLib.Repositories;
using Core.FacadeLib.Commands.DTOs;
using Exhibition.SharedKernelLib.Exceptions;
using Moq;

namespace Core.ApplicationLib.Tests;

// Inde i namespacet, så klassen Exhibition findes før namespacet Exhibition
using Core.DomainLib.Entities;

// Tester oprettelse, ændring og sletning af udstillinger. Repository er en mock
public class ExhibitionHandlerTest
{
    private readonly Mock<IExhibitionRepository> repository = new();

    // ---------- Opret ----------

    // Udstillingen gemmes med trimmet tekst, og id'et returneres
    [Fact]
    public async Task Create_Saves_Exhibition()
    {
        var handler = new CreateExhibitionHandler(repository.Object);

        var id = await handler.HandleAsync(new ExhibitionCreateCommand("  Genbrugsbyen  ", "Lær om affald"));

        Assert.NotEqual(Guid.Empty, id);
        repository.Verify(r => r.AddAsync(It.Is<Exhibition>(e =>
            e.Id == id && e.Title == "Genbrugsbyen" && e.Description == "Lær om affald")), Times.Once);
    }

    // Uden titel gemmes intet
    [Fact]
    public async Task Create_Rejects_Missing_Title()
    {
        var handler = new CreateExhibitionHandler(repository.Object);

        await Assert.ThrowsAsync<DomainException>(() =>
            handler.HandleAsync(new ExhibitionCreateCommand("   ", null)));

        repository.Verify(r => r.AddAsync(It.IsAny<Exhibition>()), Times.Never);
    }

    // ---------- Ændr ----------

    // Den eksisterende udstilling ændres og gemmes
    [Fact]
    public async Task Update_Changes_And_Saves_Exhibition()
    {
        var exhibition = Exhibition.Create("Gammel titel");
        repository.Setup(r => r.GetByIdAsync(exhibition.Id)).ReturnsAsync(exhibition);
        var handler = new UpdateExhibitionHandler(repository.Object);

        await handler.HandleAsync(new ExhibitionUpdateCommand(exhibition.Id, "Ny titel", "Ny beskrivelse"));

        Assert.Equal("Ny titel", exhibition.Title);
        Assert.Equal("Ny beskrivelse", exhibition.Description);
        repository.Verify(r => r.UpdateAsync(exhibition), Times.Once);
    }

    // En udstilling der ikke findes, giver NotFound (API'et svarer 404)
    [Fact]
    public async Task Update_Throws_NotFound_When_Exhibition_Is_Missing()
    {
        var handler = new UpdateExhibitionHandler(repository.Object);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new ExhibitionUpdateCommand(Guid.NewGuid(), "Titel", null)));

        repository.Verify(r => r.UpdateAsync(It.IsAny<Exhibition>()), Times.Never);
    }

    // Domænets regler gælder også ved ændring, og intet gemmes ved fejl
    [Fact]
    public async Task Update_Rejects_Missing_Title()
    {
        var exhibition = Exhibition.Create("Titel");
        repository.Setup(r => r.GetByIdAsync(exhibition.Id)).ReturnsAsync(exhibition);
        var handler = new UpdateExhibitionHandler(repository.Object);

        await Assert.ThrowsAsync<DomainException>(() =>
            handler.HandleAsync(new ExhibitionUpdateCommand(exhibition.Id, "", null)));

        repository.Verify(r => r.UpdateAsync(It.IsAny<Exhibition>()), Times.Never);
    }

    // ---------- Slet ----------

    [Fact]
    public async Task Delete_Deletes_Exhibition()
    {
        var exhibition = Exhibition.Create("Titel");
        repository.Setup(r => r.GetByIdAsync(exhibition.Id)).ReturnsAsync(exhibition);
        var handler = new DeleteExhibitionHandler(repository.Object);

        await handler.HandleAsync(new ExhibitionDeleteCommand(exhibition.Id));

        repository.Verify(r => r.DeleteAsync(exhibition), Times.Once);
    }

    [Fact]
    public async Task Delete_Throws_NotFound_When_Exhibition_Is_Missing()
    {
        var handler = new DeleteExhibitionHandler(repository.Object);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new ExhibitionDeleteCommand(Guid.NewGuid())));

        repository.Verify(r => r.DeleteAsync(It.IsAny<Exhibition>()), Times.Never);
    }

    // ---------- Farvetema ----------

    [Fact]
    public async Task ChangeTheme_Saves_Theme()
    {
        var exhibition = Exhibition.Create("Affaldets rejse");
        repository.Setup(r => r.GetByIdAsync(exhibition.Id)).ReturnsAsync(exhibition);
        var handler = new ChangeExhibitionThemeHandler(repository.Object);

        await handler.HandleAsync(new ExhibitionThemeCommand(exhibition.Id, "hav"));

        Assert.Equal("hav", exhibition.Theme);
        repository.Verify(r => r.UpdateAsync(exhibition), Times.Once);
    }

    [Fact]
    public async Task ChangeTheme_Throws_NotFound_When_Missing()
    {
        var handler = new ChangeExhibitionThemeHandler(repository.Object);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new ExhibitionThemeCommand(Guid.NewGuid(), "hav")));
    }
}
