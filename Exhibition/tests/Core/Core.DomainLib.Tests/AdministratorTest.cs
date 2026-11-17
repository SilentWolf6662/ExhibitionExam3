using Exhibition.SharedKernelLib.Exceptions;

namespace Core.DomainLib.Tests;

using Core.DomainLib.Entities;

// Tester reglerne for Administrator
public class AdministratorTest
{
    // Gyldig admin får Id, brugernavn og hash
    [Fact]
    public void Create_Administrator()
    {
        var admin = new Administrator("kirstine", "hash123");

        Assert.NotEqual(Guid.Empty, admin.Id);
        Assert.Equal("kirstine", admin.Username);
        Assert.Equal("hash123", admin.PasswordHash);
    }

    // Mellemrum fjernes og brugernavnet gemmes med små bogstaver
    [Fact]
    public void Username_Is_Trimmed_And_Lowercase()
    {
        // Så "Kirstine" og "kirstine" er den samme bruger ved login
        var admin = new Administrator("  Kirstine  ", "hash123");

        Assert.Equal("kirstine", admin.Username);
    }

    // Brugernavn er påkrævet
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_Administrator_Without_Username_Throws(string? username)
    {
        Assert.Throws<DomainException>(() => new Administrator(username!, "hash123"));
    }

    // Brugernavnet må højst være 50 tegn
    [Fact]
    public void Create_Administrator_With_Too_Long_Username_Throws()
    {
        Assert.Throws<DomainException>(() => new Administrator(new string('a', 51), "hash123"));
    }

    // Adgangskode (hash) er påkrævet
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_Administrator_Without_Password_Throws(string? passwordHash)
    {
        Assert.Throws<DomainException>(() => new Administrator("kirstine", passwordHash!));
    }

    // Admin kan skifte adgangskode
    [Fact]
    public void Change_Password()
    {
        var admin = new Administrator("kirstine", "gammelHash");

        admin.ChangePassword("nyHash");

        Assert.Equal("nyHash", admin.PasswordHash);
    }

    // Et fejlet skift beholder det gamle hash
    [Fact]
    public void Change_Password_To_Empty_Throws_And_Keeps_Old()
    {
        var admin = new Administrator("kirstine", "gammelHash");

        Assert.Throws<DomainException>(() => admin.ChangePassword(""));
        Assert.Equal("gammelHash", admin.PasswordHash);
    }
}
