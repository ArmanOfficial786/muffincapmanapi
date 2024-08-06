namespace Security.Application.Commands.CompanyRoleCommands.DeleteCompanyRole;
public class DeleteCompanyRoleCommandHandler : IRequestHandler<DeleteCompanyRoleCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteCompanyRoleCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Response<string>> Handle(DeleteCompanyRoleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var companyRoleRepo = _unitOfWork.Repository<CompanyRole>();
            var role = await companyRoleRepo.GetByIdAsync(request.id);
            if (role == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            role.Terminate();
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<string>.SuccessResponse("Successfully Deleted");
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
