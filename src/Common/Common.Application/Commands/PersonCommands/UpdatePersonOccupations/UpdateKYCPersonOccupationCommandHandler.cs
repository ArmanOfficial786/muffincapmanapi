namespace Common.Application.Commands.PersonCommands.UpdatePersonOccupations;

public class UpdateKYCPersonOccupationCommandHandler
    : IRequestHandler<UpdateKYCPersonOccupationCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public UpdateKYCPersonOccupationCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper
    )
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(
        UpdateKYCPersonOccupationCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var customerRepo = _unitOfWork.Repository<CustomerUser>();
            var occupationRepo = _unitOfWork.Repository<OccupationType>();

            var customerId =
                _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();

            var customerUser = customerRepo
                .GetAll(x => x.Customer.Id == customerId, null, x => x.Customer.Person!.Occupations)
                .SingleOrDefault();
            if (
                customerUser == null
                || customerUser.Customer.Person == null
                || customerUser.Customer.Person.Occupations == null
            )
            {
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            for (int i = 0; i < customerUser.Customer.Person.Occupations.Count; i++)
            {
                KYCOccupationViewModel? requestOccupation = request.Occupations.SingleOrDefault(o =>
                    o.Id == customerUser.Customer.Person.Occupations.ElementAt(i).Id
                );
                if (requestOccupation == null)
                {
                    customerUser.Customer.Person.Occupations.ElementAt(i).Terminate();
                }
                else
                {
                    OccupationType occupationType =
                        (
                            await occupationRepo.GetSingleOrDefaultAsync(
                                d => d.Id == requestOccupation.OccupationTypeId,
                                false,
                                cancellationToken
                            )
                        ) ?? throw new Exception("Invalid Occupation");
                    customerUser
                        .Customer.Person.Occupations.ElementAt(i)
                        .UpdatePersonOccupation(
                            requestOccupation.SeqNo,
                            requestOccupation.AnnualIncome,
                            occupationType
                        );
                }
            }
            IEnumerable<KYCOccupationViewModel> occupationsToAdd = request.Occupations.Where(o =>
                o.Id == null
            );
            foreach (KYCOccupationViewModel occupation in occupationsToAdd)
            {
                customerUser.Customer.Person.AddOccupation(
                    new PersonOccupation(
                        occupation.SeqNo,
                        occupation.AnnualIncome,
                        (
                            await occupationRepo.GetSingleOrDefaultAsync(
                                d => d.Id == occupation.OccupationTypeId,
                                false,
                                cancellationToken
                            )
                        )!
                    )
                );
            }
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<PersonQueryViewModel>.SuccessResponse(
                _mapper.Map<PersonQueryViewModel>(customerUser.Customer.Person),
                Messages.UpdatedSuccessfully
            );
        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
