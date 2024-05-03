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
            UserRegistration? entity = new(0, request.Boid, request.OtpType ?? 0, request.OtpContact, 0, 0);
            userRepo.Insert(entity);
            _unitOfWork.SaveChanges();   
            await Task.Delay(0, cancellationToken);
            var users = userRepo.GetAll().ProjectTo<UserRegistrationViewModel>(_mapper.ConfigurationProvider).ToList();
            return Response<UserRegistrationViewModel>.FailureResponse(Errors.NotFound);

        }
        catch (Exception ex)
        {
            return Response<UserRegistrationViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
