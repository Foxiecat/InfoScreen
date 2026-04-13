using InfoScreen.Api.Features.Companies.DTOs;
using InfoScreen.Api.Features.Shared.Interfaces;

namespace InfoScreen.Api.Features.Companies.Interfaces;

public interface ICompanyMapper : IBaseMapper<FirmaRequest, FirmaResponse, Company>;
