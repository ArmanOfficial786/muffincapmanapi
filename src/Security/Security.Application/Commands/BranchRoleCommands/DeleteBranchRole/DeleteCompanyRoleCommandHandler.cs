namespace Security.Application.Commands.BranchRoleCommands.DeleteBranchRole;
public class DeleteBranchRoleCommandHandler : IRequestHandler<DeleteBranchRoleCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteBranchRoleCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Response<string>> Handle(DeleteBranchRoleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var branchRoleRepo = _unitOfWork.Repository<BranchRole>();
            BranchRole? role = await branchRoleRepo.GetSingleOrDefaultAsync(x => x.Id == request.id, true, cancellationToken);
            if (role == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            role.Terminate();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<string>.SuccessResponse("Successfully Deleted");
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
