namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionPersonInfoCommands.DeleteInstitutionContactPersonInfo;
internal class DeleteInstitutionContactPersonInfoCommandHandler : IRequestHandler<DeleteInstitutionContactPersonInfoCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public DeleteInstitutionContactPersonInfoCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<string>> Handle(DeleteInstitutionContactPersonInfoCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var instContactPersonRepo = _unitOfWork.Repository<DirtyInstitutionContactPerson>();

            var addressToDelete = await instContactPersonRepo.GetByIdAsync(request.id);
            if (addressToDelete == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            addressToDelete.Terminate();
            _ = await _unitOfWork.SaveChangesAsync();
            return Response<string>.SuccessResponse("Successfully Deleted");

        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
