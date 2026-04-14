using InfoScreen.Containers;
using InfoScreen.Models;

namespace InfoScreen.Tests.Containers;

public class CompanyStateContainerTests
{
    [Fact]
    public void SetValue_UpdatesValue_AndRaisesChangedEvent()
    {
        CompanyStateContainer sut = new();
        var changedEvents = 0;
        sut.onChanged += () => changedEvents++;
        var company = CreateCompany("Alpha");

        sut.SetValue(company);

        Assert.Same(company, sut.Value);
        Assert.Equal(1, changedEvents);
    }

    [Fact]
    public void SetList_UpdatesValues_AndRaisesChangedEvent()
    {
        CompanyStateContainer sut = new();
        var changedEvents = 0;
        sut.onChanged += () => changedEvents++;
        var companies = new List<Company> { CreateCompany("Alpha"), CreateCompany("Beta") };

        sut.SetList(companies);

        Assert.Same(companies, sut.Values);
        Assert.Equal(1, changedEvents);
    }

    private static Company CreateCompany(string name) =>
        new()
        {
            Id = Guid.NewGuid(),
            Name = name,
            Logo = "images/logos/logo.png",
            Email = "post@rg15.no",
            Phone = "12345678",
            Floor = "1",
            Info = "Info",
            Map = "images/maps/map.png",
        };
}
