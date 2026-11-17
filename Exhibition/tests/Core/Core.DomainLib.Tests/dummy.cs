using Core.DomainLib.Entities;

namespace Core.DomainLib.Tests;

public class FactboxTest
{
    [Fact]
    public void Create_FactBox()
    {
        var factBox = new FactBox();

        Assert.NotNull(factBox);
    }
}
