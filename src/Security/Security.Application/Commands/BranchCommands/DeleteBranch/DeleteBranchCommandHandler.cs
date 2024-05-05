namespace Security.Application.Commands.BranchCommands.DeleteBranch;
public class DeleteBranchCommandHandler : IRequestHandler<DeleteBranchCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteBranchCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Response<string>> Handle(DeleteBranchCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var branchRepo = _unitOfWork.Repository<Branch>();

            Branch? branch = await branchRepo.GetSingleOrDefaultAsync(x => x.Id == request.Id, true, cancellationToken);
            if (branch == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            branch.Terminate();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<string>.SuccessResponse("Successfully Deleted");
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
