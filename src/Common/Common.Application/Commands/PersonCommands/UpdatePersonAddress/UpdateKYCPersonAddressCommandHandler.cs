

namespace Common.Application.Commands.PersonCommands.UpdatePersonAddress;
public class UpdateKYCPersonAddressCommandHandler : IRequestHandler<UpdateKYCPersonAddressCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;
    public UpdateKYCPersonAddressCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper
    )
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }
    public async Task<Response<PersonQueryViewModel>> Handle(UpdateKYCPersonAddressCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var customerRepo = _unitOfWork.Repository<CustomerUser>();
            var customerId = _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();

            var customerUser = customerRepo
                .GetAll(x => x.Customer.Id == customerId, null, x => x.Customer.Person!.Addresses)
                .SingleOrDefault();
            if (customerUser == null || customerUser.Customer.Person == null || customerUser.Customer.Person.Addresses == null)
            {
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            for(int i = 0; i < customerUser.Customer.Person.Addresses.Count; i++)
            {
                // TODO update addresses here
            }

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
