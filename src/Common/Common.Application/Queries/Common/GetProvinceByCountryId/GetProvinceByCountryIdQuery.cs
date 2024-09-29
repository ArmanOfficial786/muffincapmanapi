namespace Common.Application.Queries.Common.GetProvinceById;

public record GetProvinceByCountryIdQuery(int countryId)
    : IRequest<Response<List<ProvinceViewModel>>>;
