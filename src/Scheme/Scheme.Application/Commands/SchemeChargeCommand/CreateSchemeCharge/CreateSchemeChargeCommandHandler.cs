using MutualFund.Application.ViewModels.MutualScheme;
using Shared.Domain.Constants;

namespace MutualFund.Application.Commands.SchemeChargeCommand.CreateSchemeCharge;
public class CreateSchemeParameterCommandHandler : IRequestHandler<CreateSchemeChargeCommand, Response<SchemeChargeViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateSchemeParameterCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }
    public async Task<Response<SchemeChargeViewModel>> Handle(CreateSchemeChargeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var schemeRepo = _unitOfWork.Repository<Scheme>();
            var schemeReg = schemeRepo.GetById(request.SchemeId);
            if (schemeReg == null)
            {
                return Response<SchemeChargeViewModel>.FailureResponse(Errors.NotFound);
            }
            var schemeChargeRepo = _unitOfWork.Repository<SchemeCharge>();
            SchemeCharge entity = new(request.ChargeType, request.CalculationMode, request.Rate, request.RangeFrom, request.RangeTo);
            _ = await schemeChargeRepo.InsertAsync(entity);
            schemeReg.AddSchemeCharge(entity);
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            var resp = _mapper.Map<SchemeChargeViewModel>(entity);
            return Response<SchemeChargeViewModel>.SuccessResponse(resp, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<SchemeChargeViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
