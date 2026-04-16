using InfoScreen.Models;
using InfoScreen.Ui;

namespace InfoScreen.Tests.Ui;

public class CompanyPresentationTests
{
    [Fact]
    public void GetName_ReturnsOriginalName()
    {
        Company company = CreateCompany();

        Assert.Equal(company.Name, CompanyPresentation.GetName(company));
    }

    [Fact]
    public void Presentation_ReturnsOriginalValues_WhenCompanyHasData()
    {
        Company company = CreateCompany();

        Assert.Equal(company.Email, CompanyPresentation.GetEmail(company));
        Assert.Equal(company.Phone, CompanyPresentation.GetPhone(company));
        Assert.Equal(company.Floor, CompanyPresentation.GetFloor(company));
        Assert.Equal(company.Info, CompanyPresentation.GetInfo(company));
        Assert.Equal("/images/logos/logo.png", CompanyPresentation.GetLogoPath(company));
        Assert.Equal("/images/maps/map.png", CompanyPresentation.GetMapPath(company));
    }

    [Fact]
    public void Presentation_ReturnsFallbackPaths_WhenLogoOrMapIsMissing()
    {
        Company company = CreateCompany();
        company.Logo = "";
        company.Map = "";

        Assert.Equal("/gfx/placeholders/company-logo.svg", CompanyPresentation.GetLogoPath(company));
        Assert.Equal("/gfx/placeholders/company-map.svg", CompanyPresentation.GetMapPath(company));
    }

    [Fact]
    public void GetSearchText_UsesDisplayedName()
    {
        Company company = CreateCompany();

        Assert.Equal(company.Name, CompanyPresentation.GetSearchText(company));
    }

    private static Company CreateCompany() =>
        new()
        {
            Id = Guid.Parse("4fcb8ce8-b11c-4d7a-9dd5-53a2ee0019e1"),
            Name = "Alpha Industries",
            Logo = "images/logos/logo.png",
            Email = "alpha@rg15.no",
            Phone = "12345678",
            Floor = "3",
            Info = "Reception in floor three",
            Map = "images/maps/map.png"
        };
}
