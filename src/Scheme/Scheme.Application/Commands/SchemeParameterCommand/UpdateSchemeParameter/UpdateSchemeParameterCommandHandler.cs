using MutualFund.Application.ViewModels.MutualScheme;
using Shared.Domain.Constants;


namespace MutualFund.Application.Commands.SchemeParameterCommand.UpdateSchemeParameter;
public class UpdateSchemeParameterCommandHandler : IRequestHandler<UpdateSchemeParameterCommand, Response<SchemeParameterViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public UpdateSchemeParameterCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }
    public async Task<Response<SchemeParameterViewModel>> Handle(UpdateSchemeParameterCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<SchemeParameter>();
            var entityToUpdate = await repo.GetByIdAsync(request.Id);
            if (entityToUpdate == null)
            {
                return Response<SchemeParameterViewModel>.FailureResponse(Errors.NotFound);
            }
            entityToUpdate.UpdateSchemeParameter(request.ParameterName, request.ParameterValue);
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);

            var resp = _mapper.Map<SchemeParameterViewModel>(entityToUpdate);
            return Response<SchemeParameterViewModel>.SuccessResponse(resp, Messages.UpdatedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<SchemeParameterViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
