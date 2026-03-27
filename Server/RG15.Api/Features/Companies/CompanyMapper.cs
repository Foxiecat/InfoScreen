using RG15.Api.Features.Companies.DTOs;
using RG15.Api.Features.Companies.Interfaces;

namespace RG15.Api.Features.Companies;

public class CompanyMapper : ICompanyMapper
{
    public Company ToEntity(FirmaRequest request)
    {
        return new Company
        {
            Name = request.Name,
            Logo = request.Logo,
            Floor = request.Floor,
            Info = request.Info,
            Email = request.Email,
            Phone = request.Phone,
            Map = request.Map
        };
    }

    public FirmaResponse ToResponse(Company entity)
    {
        return new FirmaResponse(
            Id: entity.Id,
            Name: entity.Name,
            Logo: entity.Logo,
            Email: entity.Email,
            Phone: entity.Phone,
            Floor: entity.Floor,
            Info: entity.Info,
            Map: entity.Map
            );
    }
}