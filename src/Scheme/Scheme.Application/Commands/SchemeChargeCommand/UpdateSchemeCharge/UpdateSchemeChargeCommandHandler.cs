using MutualFund.Application.ViewModels.MutualScheme;
using Shared.Domain.Constants;

namespace MutualFund.Application.Commands.SchemeChargeCommand.UpdateSchemeCharge;

public class UpdateSchemeChargeCommandHandler : IRequestHandler<UpdateSchemeChargeCommand, Response<SchemeChargeViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public UpdateSchemeChargeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<SchemeChargeViewModel>> Handle(UpdateSchemeChargeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<SchemeCharge>();
            var entityToUpdate = await repo.GetByIdAsync(request.Id);
            if (entityToUpdate == null)
            {
                return Response<SchemeChargeViewModel>.FailureResponse(Errors.NotFound);
            }
            entityToUpdate.UpdateSchemeCharge(request.ChargeType, request.CalculationMode, request.Rate, request.RangeFrom, request.RangeTo);
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<SchemeChargeViewModel>.SuccessResponse(_mapper.Map<SchemeChargeViewModel>(entityToUpdate));
        }
        catch (Exception ex)
        {
            return Response<SchemeChargeViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
