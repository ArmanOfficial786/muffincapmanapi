namespace Common.Application.Commands.PersonCommands.UpdatePersonRelatives;

public class UpdateKYCPersonRelativesCommandHandler
    : IRequestHandler<UpdateKYCPersonRelativesCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public UpdateKYCPersonRelativesCommandHandler(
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
        UpdateKYCPersonRelativesCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var customerRepo = _unitOfWork.Repository<CustomerUser>();
            var personRelativeRepo = _unitOfWork.Repository<PersonRelative>();
            var relationRepo = _unitOfWork.Repository<RelationType>();

            var customerId =
                _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();

            var customerUser = customerRepo
                .GetAll(x => x.Customer.Id == customerId, null, x => x.Customer.Person!.Relatives)
                .SingleOrDefault();
            if (
                customerUser == null
                || customerUser.Customer.Person == null
                || customerUser.Customer.Person.Relatives == null
            )
            {
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            for (int i = 0; i < customerUser.Customer.Person.Relatives.Count; i++)
            {
                KYCRelativeViewModel? requestRelative = request.Relatives.SingleOrDefault(r =>
                    r.Id == customerUser.Customer.Person.Relatives.ElementAt(i).Id
                );
                if (requestRelative == null)
                {
                    // customerUser.Customer.Person.Relatives.ElementAt(i).Terminate();
                    // TODO implement relative deletion
                }
                else
                {
                    RelationType relationType =
                        (
                            await relationRepo.GetSingleOrDefaultAsync(
                                d => d.Id == requestRelative.RelationTypeId,
                                false,
                                cancellationToken
                            )
                        ) ?? throw new Exception("Invalid Relation");
                    PersonRelative relativePerson =
                        personRelativeRepo
                            .GetAll(
                                p => p.Id == customerUser.Customer.Person.Relatives.ElementAt(i).Id,
                                null,
                                p => p.Relative
                            )
                            .SingleOrDefault() ?? throw new Exception("Cannot find relative");
                    relativePerson.Relative.FirstName = requestRelative.Relative.FirstName;
                    relativePerson.Relative.MiddleName = requestRelative.Relative.MiddleName;
                    relativePerson.Relative.LastName = requestRelative.Relative.LastName;
                    relativePerson.Relative.Gender = requestRelative.Relative.Gender;

                    customerUser
                        .Customer.Person.Relatives.ElementAt(i)
                        .UpdateRelative(requestRelative.Nominee, relationType);
                }
            }
            IEnumerable<KYCRelativeViewModel> relativesToAdd = request.Relatives.Where(o =>
                o.Id == null
            );
            foreach (KYCRelativeViewModel relative in relativesToAdd)
            {
                Person newRelativePerson =
                    new(
                        relative.Relative.FirstName,
                        relative.Relative.MiddleName,
                        relative.Relative.LastName,
                        relative.Relative.Gender,
                        null,
                        relative.Relative.Photo,
                        null
                    );
                customerUser.Customer.Person.AddRelative(
                    new PersonRelative(
                        relative.Nominee,
                        newRelativePerson,
                        (
                            await relationRepo.GetSingleOrDefaultAsync(
                                d => d.Id == relative.RelationTypeId,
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
