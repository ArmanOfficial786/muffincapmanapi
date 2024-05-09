using Onboarding.Application.Commands.PersonRegistration.PersonAddressCommands.DeletePersonAddress;

namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionAddressCommands.DeleteInstitutionAddress;
public class DeleteInstitutionAddressCommandHandler : IRequestHandler<DeleteInstitutionAddressCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public DeleteInstitutionAddressCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<string>> Handle(DeleteInstitutionAddressCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var addressRepo = _unitOfWork.Repository<DirtyInstitutionAddress>();

            var addressToDelete = await addressRepo.GetByIdAsync(request.id);
            if (addressToDelete == null)
            {

                return Response<string>.FailureResponse(Errors.NotFound);
            }
            addressToDelete.Terminate();
            await _unitOfWork.SaveChangesAsync();
            return Response<string>.SuccessResponse("Successfully Deleted");

        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
