using MutualFund.Application.ViewModels.MutualScheme;
using Shared.Domain.Constants;

namespace MutualFund.Application.Commands.SchemeParameterCommand.CreateSchemeParameter;
public class CreateSchemeParameterCommandHandler : IRequestHandler<CreateSchemeParameterCommand, Response<SchemeParameterViewModel>>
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
    public async Task<Response<SchemeParameterViewModel>> Handle(CreateSchemeParameterCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var schemeRepo = _unitOfWork.Repository<Scheme>();
            var schemeReg = schemeRepo.GetById(request.schemeId);
            if (schemeReg == null)
            {
                return Response<SchemeParameterViewModel>.FailureResponse(Errors.NotFound);
            }

            var repo = _unitOfWork.Repository<SchemeParameter>();
            SchemeParameter entity = new(schemeReg, request.ParameterName, request.ParameterValue);
            _ = await repo.InsertAsync(entity);
            schemeReg.AddSchemParameter(entity);
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            var resp = _mapper.Map<SchemeParameterViewModel>(entity);
            return Response<SchemeParameterViewModel>.SuccessResponse(resp, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<SchemeParameterViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
