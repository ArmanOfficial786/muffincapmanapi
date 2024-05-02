using Onboarding.Domain.Entities;
using Shared.Application.ViewModel.CommandViewModels;

namespace Onboarding.Application.Commands.UserRegistrationCommands.CreateUserRegistration;
public class CreateUserRegistrationCommandHandler:IRequestHandler<CreateUserRegistrationCommand, Response<UserRegistrationViewModel>>
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateUserRegistrationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<UserRegistrationViewModel>> Handle(CreateUserRegistrationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();
            var existingUser =userRepo.GetById(request.Boid ?? "");
            if (existingUser != null)
            {
                //check verification status
            }
            else
            { 
            }
            var personRepo = _unitOfWork.Repository<DirtyPerson>();
            var institutionRepo = _unitOfWork.Repository<DirtyInstitution>();
            await Task.Delay(0, cancellationToken);
            var users = userRepo.GetAll();

            return Response<UserRegistrationViewModel>.FailureResponse(Errors.NotFound);

        }
        catch (Exception ex)
        {
            return Response<UserRegistrationViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
