using MutualFund.Application.ViewModels.MutualNav;
using MutualFund.Domain.Entities.NavEntities;
using Shared.Domain.Constants;

namespace MutualFund.Application.Commands.NavCommand.CreateNav;
public class CreateNavCommandHandler : IRequestHandler<CreateNavCommand, Response<NavViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateNavCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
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
            _ = await NavRepo.InsertAsync(entity);
            schemeReg.AddNav(entity);
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            var resp = _mapper.Map<NavViewModel>(entity);
            return Response<NavViewModel>.SuccessResponse(resp, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<NavViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
