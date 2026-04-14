using System.Text.RegularExpressions;
using InfoScreen.Models;
using InfoScreen.Ui;

namespace InfoScreen.Tests.Ui;

public class CompanyPresentationTests
{
    [Fact]
    public void GetName_ReturnsDeterministicStudioCode_WhenAnonymized()
    {
        Company company = CreateCompany();

        string first = CompanyPresentation.GetName(company, anonymize: true);
        string second = CompanyPresentation.GetName(company, anonymize: true);

        Assert.Equal(first, second);
        Assert.Matches(new Regex("^Studio [0-9]{3}$"), first);
    }

    [Fact]
    public void Presentation_ReturnsOriginalValues_WhenNotAnonymized()
    {
        Company company = CreateCompany();

        Assert.Equal(company.Name, CompanyPresentation.GetName(company, anonymize: false));
        Assert.Equal(company.Email, CompanyPresentation.GetEmail(company, anonymize: false));
        Assert.Equal(company.Phone, CompanyPresentation.GetPhone(company, anonymize: false));
        Assert.Equal(company.Floor, CompanyPresentation.GetFloor(company, anonymize: false));
        Assert.Equal(company.Info, CompanyPresentation.GetInfo(company, anonymize: false));
        Assert.Equal("/images/logos/logo.png", CompanyPresentation.GetLogoPath(company, anonymize: false));
        Assert.Equal("/images/maps/map.png", CompanyPresentation.GetMapPath(company, anonymize: false));
    }

    [Fact]
    public void Presentation_ReturnsAnonymizedAndFallbackValues_WhenAnonymizedOrPathsMissing()
    {
        Company company = CreateCompany();
        company.Logo = "";
        company.Map = "";

        Assert.Equal("hidden@private.local", CompanyPresentation.GetEmail(company, anonymize: true));
        Assert.Equal("XX XX XX XX", CompanyPresentation.GetPhone(company, anonymize: true));
        Assert.Equal("Skjult", CompanyPresentation.GetFloor(company, anonymize: true));
        Assert.Equal("Detaljer er skjult i anonym modus.", CompanyPresentation.GetInfo(company, anonymize: true));
        Assert.Equal("/images/placeholders/company-logo.svg", CompanyPresentation.GetLogoPath(company, anonymize: true));
        Assert.Equal("/images/placeholders/company-map.svg", CompanyPresentation.GetMapPath(company, anonymize: true));

        Assert.Equal("/images/placeholders/company-logo.svg", CompanyPresentation.GetLogoPath(company, anonymize: false));
        Assert.Equal("/images/placeholders/company-map.svg", CompanyPresentation.GetMapPath(company, anonymize: false));
    }

    [Fact]
    public void GetSearchText_UsesDisplayedName()
    {
        Company company = CreateCompany();

        string searchTextAnonymized = CompanyPresentation.GetSearchText(company, anonymize: true);
        string searchTextOriginal = CompanyPresentation.GetSearchText(company, anonymize: false);

        Assert.Equal(CompanyPresentation.GetName(company, anonymize: true), searchTextAnonymized);
        Assert.Equal(company.Name, searchTextOriginal);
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
