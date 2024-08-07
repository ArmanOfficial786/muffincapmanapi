using MutualFund.Application.ViewModels.SchemeViewModels;
using Security.Domain.Entities;
using Shared.Domain.Constants;

namespace MutualFund.Application.Commands.SchemeCommands.UpdateScheme;
public class UpdateSchemeCommandHandler : IRequestHandler<UpdateSchemeCommand, Response<SchemeViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public UpdateSchemeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<SchemeViewModel>> Handle(UpdateSchemeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var companyRepo = _unitOfWork.Repository<Company>();
            var companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();
            var repo = _unitOfWork.Repository<Scheme>();
            var scheme = await repo.GetSingleOrDefaultAsync(x => x.Id == request.Id && x.Company.Id == companyId, false, cancellationToken);
            if (scheme == null)
            {
                return Response<SchemeViewModel>.FailureResponse(Errors.NotFound);
            }
            var newScheme = _mapper.Map<Scheme>(request);
            scheme.Update(newScheme);
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<SchemeViewModel>.SuccessResponse(_mapper.Map<SchemeViewModel>(scheme));
        }
        catch (Exception ex)
        {
            return Response<SchemeViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }


}
