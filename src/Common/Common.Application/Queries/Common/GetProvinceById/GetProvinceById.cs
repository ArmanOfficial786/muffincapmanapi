using Common.Application.Queries.Common.ViewModels;

namespace Common.Application.Queries.Common.GetProvinceById;
public record GetProvinceByIdQuery(int countryId) : IRequest<Response<List<ProvinceViewModel>>>;

