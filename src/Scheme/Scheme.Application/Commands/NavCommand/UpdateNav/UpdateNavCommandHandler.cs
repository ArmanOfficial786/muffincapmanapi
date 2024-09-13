using MutualFund.Application.ViewModels.MutualNav;
using MutualFund.Domain.Entities.NavEntities;
using Shared.Domain.Constants;

namespace MutualFund.Application.Commands.NavCommand.UpdateNav;
public class UpdateNavCommandHandler : IRequestHandler<UpdateNavCommand, Response<NavViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public UpdateNavCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<NavViewModel>> Handle(UpdateNavCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<Nav>();
            var entityToUpdate = await repo.GetByIdAsync(request.Id);
            if (entityToUpdate == null)
            {
                return Response<NavViewModel>.FailureResponse(Errors.NotFound);
            }
            entityToUpdate.updateNav(request.NavValue, request.NavDate, request.RedemptionComplete, request.AllocationComplete);
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);

            var resp = _mapper.Map<NavViewModel>(entityToUpdate);
            return Response<NavViewModel>.SuccessResponse(resp, Messages.UpdatedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<NavViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
