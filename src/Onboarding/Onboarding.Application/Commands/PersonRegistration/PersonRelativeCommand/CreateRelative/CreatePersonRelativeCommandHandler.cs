namespace Onboarding.Application.Commands.PersonRegistration.PersonRelativeCommand.CreateRelative;

public class CreatePersonRelativeCommandHandler
    : IRequestHandler<CreatePersonRelativeCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreatePersonRelativeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(
        CreatePersonRelativeCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();
            var documentRepo = _unitOfWork.Repository<DocumentType>();
            var relationTypeRepo = _unitOfWork.Repository<RelationType>();
            var occupationTypeRepo = _unitOfWork.Repository<OccupationType>();
            var countryRepo = _unitOfWork.Repository<Country>();
            var provinceRepo = _unitOfWork.Repository<Province>();
            var districtRepo = _unitOfWork.Repository<District>();
            var municipalityRepo = _unitOfWork.Repository<Municipality>();
            var wardRepo = _unitOfWork.Repository<Ward>();
#pragma warning disable CS8602
            var userReg = userRepo
                .GetAll(x => x.Id == request.Id, null, x => x.Person, x => x.Person.Relatives)
                .FirstOrDefault();
            if (userReg == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            var person = userReg.Person;
            foreach (var p in request.Relatives)
            {
                var personToadd = p.Person;
                DirtyPerson? AddPerson =
                    new(
                        personToadd.FirstName,
                        personToadd.MiddleName,
                        personToadd.LastName,
                        personToadd.Gender,
                        personToadd.Dob,
                        personToadd.Photo,
                        personToadd.Boid
                    );
                var relationType = relationTypeRepo.GetById(p.RelationTypeId);
                if (relationType == null || person == null)
                    return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
                person.AddRelative(AddPerson, relationType, p.Nominee);
            }
            _ = await _unitOfWork.SaveChangesAsync();
            var viewModel = _mapper.Map<PersonQueryViewModel>(person);
            return Response<PersonQueryViewModel>.SuccessResponse(
                viewModel,
                Messages.SavedSuccessfully
            );
        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
