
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
            CompanyRole? role = await companyRoleRepo.GetByIdAsync(request.id);
            if (role != null)
            {
                role.Terminate();
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return Response<string>.SuccessResponse("Successfully Deleted");
            }
            return Response<string>.FailureResponse(Errors.NotFound);
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
