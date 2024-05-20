using System.ComponentModel.Design;
using Microsoft.AspNetCore.Http.HttpResults;
using Security.Domain.Entities;
using Shared.Domain.Constants;

namespace MutualFund.Application.Commands.SchemeChargeCommand.CreateSchemeCharge;
public class CreateSchemeChargeCommandHandler:IRequestHandler<CreateSchemeChargeCommand, Response<SchemeChargeViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateSchemeChargeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }
    public async Task<Response<SchemeChargeViewModel>> Handle(CreateSchemeChargeCommand request, CancellationToken cancellationToken)
    {
        try
        {

            //var userRepo = _unitOfWork.Repository<User>();

            //var loggedUser = _currentUserService.UserInfo?.Id ?? throw new UnauthorizedAccessException();
            //User? entryBy = await userRepo.GetSingleOrDefaultAsync(x => x.Id == loggedUser, false, cancellationToken);

            var schemeRepo = _unitOfWork.Repository<Scheme>();
            var schemeReg = schemeRepo
                .GetById(request.schemeId);
                 if (schemeReg == null) 
                    {
                return Response<SchemeChargeViewModel>.FailureResponse(Errors.NotFound);
                 }                      
             
            var repo = _unitOfWork.Repository<SchemeCharge>();
            SchemeCharge entity = new(request.ChargeType, request.CalculationMode, request.Rate, request.RangeFrom, request.RangeTo);
            await repo.InsertAsync(entity);
            schemeReg.AddSchemeCharge(entity);
            //base.SetEntry(entryBy);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var resp = _mapper.Map<SchemeChargeViewModel>(entity);
            return Response<SchemeChargeViewModel>.SuccessResponse(resp, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<SchemeChargeViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
