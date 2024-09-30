namespace Common.Application.Queries.Common.GetDistrictByProvinceId;

public record GetDistrictByProvinceIdQuery(int provinceId)
    : IRequest<Response<List<DistrictViewModel>>>;
