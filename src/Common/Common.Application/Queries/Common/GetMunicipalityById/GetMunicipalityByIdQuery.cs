namespace Common.Application.Queries.Common.GetMunicipalityById;

public record GetMunicipalityByIdQuery(int provinceId) : IRequest<Response<List<MunicipalityViewModel>>>;
