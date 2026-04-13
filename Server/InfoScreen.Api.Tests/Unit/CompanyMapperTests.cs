using InfoScreen.Api.Features.Companies;
using InfoScreen.Api.Features.Companies.DTOs;

namespace InfoScreen.Api.Tests.Unit;

public class CompanyMapperTests
{
    [Fact]
    public void ToEntity_MapsAllRequestFields()
    {
        CompanyMapper mapper = new();
        FirmaRequest request = new()
        {
            Name = "Mapper Company",
            Floor = "4 etg",
            Info = "Mapper info",
            Email = "mapper@rg15.no",
            Phone = "99887766",
            Logo = "images/logos/mapper.png",
            Map = "images/maps/mapper.png"
        };

        Company entity = mapper.ToEntity(request);

        Assert.Equal(request.Name, entity.Name);
        Assert.Equal(request.Floor, entity.Floor);
        Assert.Equal(request.Info, entity.Info);
        Assert.Equal(request.Email, entity.Email);
        Assert.Equal(request.Phone, entity.Phone);
        Assert.Equal(request.Logo, entity.Logo);
        Assert.Equal(request.Map, entity.Map);
    }

    [Fact]
    public void ToResponse_MapsAllEntityFields()
    {
        CompanyMapper mapper = new();
        Company entity = new()
        {
            Id = Guid.NewGuid(),
            Name = "Mapper Company",
            Floor = "4 etg",
            Info = "Mapper info",
            Email = "mapper@rg15.no",
            Phone = "99887766",
            Logo = "images/logos/mapper.png",
            Map = "images/maps/mapper.png"
        };

        FirmaResponse response = mapper.ToResponse(entity);

        Assert.Equal(entity.Id, response.Id);
        Assert.Equal(entity.Name, response.Name);
        Assert.Equal(entity.Floor, response.Floor);
        Assert.Equal(entity.Info, response.Info);
        Assert.Equal(entity.Email, response.Email);
        Assert.Equal(entity.Phone, response.Phone);
        Assert.Equal(entity.Logo, response.Logo);
        Assert.Equal(entity.Map, response.Map);
    }
}
