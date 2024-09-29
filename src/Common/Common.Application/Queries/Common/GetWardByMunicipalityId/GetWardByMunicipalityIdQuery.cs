namespace Common.Application.Queries.Common.GetWardByMunicipalityId;

public record GetWardByMunicipalityIdQuery(int municipalityId)
    : IRequest<Response<List<WardViewModel>>>;
