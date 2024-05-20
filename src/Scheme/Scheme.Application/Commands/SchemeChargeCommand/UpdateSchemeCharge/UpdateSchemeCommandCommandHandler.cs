using AutoMapper;
using MutualFund.Domain.Entities.SchemeEntities;
using Shared.Domain.Constants;
using Shared.Domain.Entities.LookupEntities;

namespace MutualFund.Application.Commands.SchemeChargeCommand.UpdateSchemeCharge;
//public class UpdateSchemeCommandCommandHandler : IRequestHandler<UpdateSchemeChargeCommand, Response<SchemeChargeViewModel>>
//{
//    private readonly IUnitOfWork _unitOfWork;
//    private readonly IMapper _mapper;
//    private readonly ICurrentUserService _currentUserService;

//    public UpdateSchemeCommandCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
//    {
//        _unitOfWork = unitOfWork;
//        _mapper = mapper;
//        _currentUserService = currentUserService;
//    }



//   public async Task<Response<SchemeChargeViewModel>> IRequestHandler<UpdateSchemeChargeCommand, Response<SchemeChargeViewModel>>.Handle(UpdateSchemeChargeCommand request, CancellationToken cancellationToken)
//    {
//        try
//        {
//            var repo = _unitOfWork.Repository<Scheme>();
//            var schemecharge = await repo.GetSingleOrDefaultAsync(x => x.Id == request.Id && x.Company.Id == _currentUserService.CompanyId, false, cancellationToken);
//            if (schemecharge == null)
//            {
//                return Response<SchemeChargeViewModel>.FailureResponse(Errors.NotFound);
//            }

//            var newScheme = _mapper.Map<Scheme>(request);
//            schemecharge.Update(newScheme);
//            await _unitOfWork.SaveChangesAsync(cancellationToken);

//            return Response<SchemeChargeViewModel>.SuccessResponse(_mapper.Map<SchemeChargeViewModel>(schemecharge));
//        }
//        catch (Exception ex)
//        {
//            return Response<SchemeChargeViewModel>.FailureResponse(Errors.Exception(ex));
//        }
//    }
//}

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

            entityToUpdate.UpdateScheme(request.ChargeType, request.CalculationMode, request.Rate,request.RangeFrom, request.RangeTo);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var resp = _mapper.Map<SchemeChargeViewModel>(entityToUpdate);
            return Response<SchemeChargeViewModel>.SuccessResponse(resp, Messages.UpdatedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<SchemeChargeViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
