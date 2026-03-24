using RG15.Api.Features.Firmaer.DTOs;
using RG15.Api.Features.Firmaer.Interfaces;

namespace RG15.Api.Features.Firmaer;

public class FirmaMapper : IFirmaMapper
{
    public Firma ToEntity(FirmaRequest request)
    {
        throw new NotImplementedException();
    }

    public FirmaResponse ToResponse(Firma entity)
    {
        return new FirmaResponse(
            Id: entity.Id,
            Navn: entity.Navn,
            LogoData: entity.LogoData,
            LogoName: entity.LogoName,
            LogoType: entity.LogoType,
            Epost: entity.Epost,
            Telefon: entity.Telefon,
            Etasje: entity.Etasje,
            Info: entity.Info,
            KartData: entity.KartData,
            KartName: entity.KartName,
            KartType: entity.KartType);
    }
}