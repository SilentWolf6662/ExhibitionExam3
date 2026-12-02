using Core.ApplicationLib.Handlers;
using Core.ApplicationLib.Repositories;
using Core.ApplicationLib.Security;
using Core.DomainLib.Entities;
using Core.FacadeLib.Commands.DTOs;
using Exhibition.SharedKernelLib.Exceptions;
using Moq;

namespace Core.ApplicationLib.Tests;

// Tester oprettelse og login af administratorer. Repository, hasher og token-service er mocks,
// så kun handlerens egen logik testes (ingen database og ingen rigtig kryptering)
public class AdministratorHandlerTest
{
    private readonly Mock<IAdministratorRepository> repository = new();
    private readonly Mock<IPasswordHasher> hasher = new();
    private readonly Mock<ITokenService> tokens = new();

    // ---------- Opret ----------

    // Adgangskoden gemmes som hash, og brugernavnet gemmes med små bogstaver
    [Fact]
    public async Task Create_Saves_Administrator_With_Hashed_Password()
    {
        hasher.Setup(h => h.Hash("hemmelig123")).Returns("HASH");
        var handler = new CreateAdministratorHandler(repository.Object, hasher.Object);

        var id = await handler.HandleAsync(new AdministratorCreateCommand("Admin", "hemmelig123"));

        Assert.NotEqual(Guid.Empty, id);
        repository.Verify(r => r.AddAsync(It.Is<Administrator>(a =>
            a.Id == id && a.Username == "admin" && a.PasswordHash == "HASH")), Times.Once);
    }

    // For kort eller tom adgangskode afvises, før noget gemmes
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("1234567")]
    public async Task Create_Rejects_Too_Short_Password(string password)
    {
        var handler = new CreateAdministratorHandler(repository.Object, hasher.Object);

        await Assert.ThrowsAsync<DomainException>(() =>
            handler.HandleAsync(new AdministratorCreateCommand("admin", password)));

        repository.Verify(r => r.AddAsync(It.IsAny<Administrator>()), Times.Never);
    }

    // To administratorer kan ikke have samme brugernavn
    [Fact]
    public async Task Create_Rejects_Taken_Username()
    {
        hasher.Setup(h => h.Hash(It.IsAny<string>())).Returns("HASH");
        repository.Setup(r => r.GetByUsernameAsync("admin")).ReturnsAsync(new Administrator("admin", "ANDET-HASH"));
        var handler = new CreateAdministratorHandler(repository.Object, hasher.Object);

        await Assert.ThrowsAsync<DomainException>(() =>
            handler.HandleAsync(new AdministratorCreateCommand("Admin", "hemmelig123")));

        repository.Verify(r => r.AddAsync(It.IsAny<Administrator>()), Times.Never);
    }

    // ---------- Login ----------

    // Rigtigt brugernavn og adgangskode giver en token
    [Fact]
    public async Task Login_Returns_Token_With_Correct_Password()
    {
        var administrator = new Administrator("admin", "HASH");
        var expected = new LoginResultDto("token", DateTime.UtcNow.AddHours(1));
        repository.Setup(r => r.GetByUsernameAsync("admin")).ReturnsAsync(administrator);
        hasher.Setup(h => h.Verify("hemmelig123", "HASH")).Returns(true);
        tokens.Setup(t => t.CreateToken(administrator)).Returns(expected);
        var handler = new LoginAdministratorHandler(repository.Object, hasher.Object, tokens.Object);

        var result = await handler.HandleAsync(new AdministratorLoginCommand("admin", "hemmelig123"));

        Assert.Equal(expected, result);
    }

    // Brugernavnet er ligegyldigt med store/små bogstaver og mellemrum
    [Fact]
    public async Task Login_Looks_Up_Username_In_Lowercase()
    {
        var handler = new LoginAdministratorHandler(repository.Object, hasher.Object, tokens.Object);

        await handler.HandleAsync(new AdministratorLoginCommand("  Admin ", "hemmelig123"));

        repository.Verify(r => r.GetByUsernameAsync("admin"), Times.Once);
    }

    // Forkert adgangskode giver ingen token
    [Fact]
    public async Task Login_Returns_Null_With_Wrong_Password()
    {
        repository.Setup(r => r.GetByUsernameAsync("admin")).ReturnsAsync(new Administrator("admin", "HASH"));
        hasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(false);
        var handler = new LoginAdministratorHandler(repository.Object, hasher.Object, tokens.Object);

        var result = await handler.HandleAsync(new AdministratorLoginCommand("admin", "forkert"));

        Assert.Null(result);
        tokens.Verify(t => t.CreateToken(It.IsAny<Administrator>()), Times.Never);
    }

    // Ukendt brugernavn giver samme svar som forkert adgangskode, så man ikke kan gætte brugernavne
    [Fact]
    public async Task Login_Returns_Null_For_Unknown_User()
    {
        var handler = new LoginAdministratorHandler(repository.Object, hasher.Object, tokens.Object);

        var result = await handler.HandleAsync(new AdministratorLoginCommand("findes-ikke", "hemmelig123"));

        Assert.Null(result);
        tokens.Verify(t => t.CreateToken(It.IsAny<Administrator>()), Times.Never);
    }

    // Tomme felter afvises uden at spørge databasen
    [Theory]
    [InlineData("", "hemmelig123")]
    [InlineData("   ", "hemmelig123")]
    [InlineData("admin", "")]
    public async Task Login_Returns_Null_When_Input_Is_Missing(string username, string password)
    {
        var handler = new LoginAdministratorHandler(repository.Object, hasher.Object, tokens.Object);

        var result = await handler.HandleAsync(new AdministratorLoginCommand(username, password));

        Assert.Null(result);
        repository.Verify(r => r.GetByUsernameAsync(It.IsAny<string>()), Times.Never);
    }
}
