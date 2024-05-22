using MutualFund.Application.ViewModals.MutualNav;
using MutualFund.Domain.Entities.NavEntities;
using Shared.Domain.Constants;

namespace MutualFund.Application.Commands.NavCommand.CreateNav;
public class CreateNavCommandHandler : IRequestHandler<CreateNavCommand, Response<NavViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateNavCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }
    public async Task<Response<NavViewModel>> Handle(CreateNavCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var schemeRepo = _unitOfWork.Repository<Scheme>();
            var schemeReg = await schemeRepo.GetByIdAsync(request.SchemeId);
            if (schemeReg == null)
            {
                return Response<NavViewModel>.FailureResponse(Errors.NotFound);
            }
            var NavRepo = _unitOfWork.Repository<Nav>();
            Nav entity = new(request.NavValue, request.NavDate, request.RedemptionComplete, request.AllocationComplete);
            await NavRepo.InsertAsync(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var resp = _mapper.Map<NavViewModel>(entity);

            return Response<NavViewModel>.SuccessResponse(resp, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<NavViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
