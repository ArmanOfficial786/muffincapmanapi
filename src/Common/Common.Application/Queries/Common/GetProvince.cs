using Common.Application.Queries.Common.ViewModels;

namespace Common.Application.Queries.Common;
public record GetProvinceQuery : IRequest<List<ProvinceViewModel>>;

public class GetProvinceHandler : IRequestHandler<GetProvinceQuery, List<ProvinceViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetProvinceHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<ProvinceViewModel>> Handle(GetProvinceQuery request, CancellationToken cancellationtoken)
    {
        var repo = _unitOfWork.Repository<Province>();
        return await repo.GetAll().ProjectTo<ProvinceViewModel>(_mapper.ConfigurationProvider).ToListAsync();
    }
}
