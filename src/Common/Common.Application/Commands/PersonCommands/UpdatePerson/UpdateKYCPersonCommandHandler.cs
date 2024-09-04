namespace Common.Application.Commands.PersonCommands.UpdatePerson;
public class UpdateKYCPersonCommandHandler : IRequestHandler<UpdateKYCPersonCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;
    public UpdateKYCPersonCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper
    )
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }
    public async Task<Response<PersonQueryViewModel>> Handle(UpdateKYCPersonCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var customerRepo = _unitOfWork.Repository<CustomerUser>();
            var customerId = _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();

            var customerUser = customerRepo.GetAll(x => x.Customer.Id == customerId, null, x => x.Customer.Person).SingleOrDefault();
            if (customerUser == null || customerUser.Customer.Person == null)
            {
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            customerUser.Customer.Person.FirstName = request.FirstName;
            customerUser.Customer.Person.MiddleName = request.MiddleName;
            customerUser.Customer.Person.LastName = request.LastName;
            customerUser.Customer.Person.Dob = request.Dob;
            customerUser.Customer.Person.Gender = request.Gender;
            customerUser.Customer.Person.Photo = request.Photo;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<PersonQueryViewModel>.SuccessResponse(
                _mapper.Map<PersonQueryViewModel>(customerUser!.Customer.Person),
                Messages.UpdatedSuccessfully
           );
        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
