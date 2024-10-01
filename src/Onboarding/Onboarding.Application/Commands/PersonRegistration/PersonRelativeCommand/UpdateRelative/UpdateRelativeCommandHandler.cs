namespace Onboarding.Application.Commands.PersonRegistration.PersonRelativeCommand.UpdateRelative;

public class UpdateRelativeCommandHandler
    : IRequestHandler<UpdateRelativeCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ISender _sender;

    public UpdateRelativeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ISender sender)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _sender = sender;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(
        UpdateRelativeCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();
            var relativeRepo = _unitOfWork.Repository<DirtyPersonRelative>();
            var documentRepo = _unitOfWork.Repository<DocumentType>();
            var relationTypeRepo = _unitOfWork.Repository<RelationType>();

#pragma warning disable CS8602
            var userReg = userRepo
                .GetAll(
                    x => x.Id == request.Id,
                    null,
                    x => x.Person,
                    x => x.Person.Relatives,
                    x => x.Person.Documents,
                    x => x.Person.Addresses,
                    x => x.Person.Contacts
                )
                .FirstOrDefault();
            if (userReg == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            var person = userReg.Person;
            var personRelatives = userReg.Person.Relatives;
            var requestIds = request.Relatives.Select(x => x.Id);
            var relativesToDelete = personRelatives.Where(x => !requestIds.Contains(x.Id)).ToList();
            if (relativesToDelete != null)
            {
                foreach (var relative in relativesToDelete)
                {
                    person.RemoveRelative(relative);
                }
            }
            foreach (var p in request.Relatives)
            {
                var personToadd = p.Person;
                if (p.Id == null)
                {
                    var relationType = relationTypeRepo.GetById(p.RelationTypeId);
                    if (relationType == null)
                        return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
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
                    person.AddRelative(AddPerson, relationType, p.Nominee);
                }
                else
                {
                    var relativeToUpdate = relativeRepo
                        .GetAll(
                            x => x.Id == p.Id,
                            null,
                            rel => rel.Relative,
                            rel => rel.Relative.Documents,
                            rel => rel.Relative.Addresses,
                            rel => rel.Relative.Contacts,
                            rel => rel.Relative.Occupations
                        )
                        .ToList();
                    var relativeTo = relativeToUpdate.FirstOrDefault(x => x.Id == p.Id);
                    var relationType = relationTypeRepo.GetById(p.RelationTypeId);
                    if (relationType == null || relativeToUpdate == null)
                        return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
                    relativeTo.UpdatePersonRelative(relationType, p.Nominee);
                    relativeTo.Relative.UpdatePerson(
                        personToadd.FirstName,
                        personToadd.MiddleName,
                        personToadd.LastName,
                        personToadd.Gender,
                        personToadd.Dob,
                        personToadd.Photo,
                        personToadd.Boid
                    );
                }
            }
            _ = await _unitOfWork.SaveChangesAsync();
            var viewModel = _mapper.Map<PersonQueryViewModel>(person);
            return Response<PersonQueryViewModel>.SuccessResponse(
                viewModel,
                Messages.UpdatedSuccessfully
            );
        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
