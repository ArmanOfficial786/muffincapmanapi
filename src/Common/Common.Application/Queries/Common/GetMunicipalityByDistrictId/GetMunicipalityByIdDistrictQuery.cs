namespace Common.Application.Queries.Common.GetMunicipalityByDistrictId;

public record GetMunicipalityByDistrictIdQuery(int districtId)
    : IRequest<Response<List<MunicipalityViewModel>>>;
