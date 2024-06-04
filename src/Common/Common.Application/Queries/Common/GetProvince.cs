using AutoMapper.Execution;

namespace Common.Application.Queries.Common;
public record GetProvinceQuery : IRequest<Response<List<ProvinceViewModel>>>;

public class GetProvinceHandler : IRequestHandler<GetProvinceQuery, Response<List<ProvinceViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetProvinceHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<ProvinceViewModel>>> Handle(GetProvinceQuery request, CancellationToken cancellationtoken)
    {
        try
        {
        var repo = _unitOfWork.Repository<Province>();
        await Task.Delay(0, cancellationtoken);
            var provinces = repo.GetAll();
            var provinceVM = _mapper.Map<List<ProvinceViewModel>>(provinces);
            if(provinceVM == null) {
                return Response<List<ProvinceViewModel>>.FailureResponse(Errors.NotFound);
            }
            return Response<List<ProvinceViewModel>>.SuccessResponse(provinceVM);

        }
        catch (Exception ex)
        {
            return Response<List<ProvinceViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
