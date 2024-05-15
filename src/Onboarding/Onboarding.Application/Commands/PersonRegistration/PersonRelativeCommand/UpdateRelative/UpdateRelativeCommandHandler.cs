using System.Security.Cryptography.X509Certificates;

namespace Onboarding.Application.Commands.PersonRegistration.PersonRelativeCommand.UpdateRelative;
public class UpdateRelativeCommandHandler : IRequestHandler<UpdateRelativeCommand, Response<PersonQueryViewModel>>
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

    public async Task<Response<PersonQueryViewModel>> Handle(UpdateRelativeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();
            var personRepo = _unitOfWork.Repository<DirtyPerson>();
            var relativeRepo = _unitOfWork.Repository<DirtyPersonRelative>();
            var documentRepo = _unitOfWork.Repository<DocumentType>();
            var relationTypeRepo = _unitOfWork.Repository<RelationType>();
            var occupationTypeRepo = _unitOfWork.Repository<OccupationType>();
            var countryRepo = _unitOfWork.Repository<Country>();
            var provinceRepo = _unitOfWork.Repository<Province>();
            var municipalityRepo = _unitOfWork.Repository<Municipality>();
#pragma warning disable CS8602
            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Person, x => x.Person.Relatives)
                .FirstOrDefault();
            if (userReg == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            var person = userReg.Person;
            var personRelatives = userReg.Person.Relatives;
            var requestIds = request.Relatives.Select(x => x.Id);
            var relativesToDelete = personRelatives.Where(x => !requestIds.Contains(x.Id));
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
                    DirtyPerson? AddPerson = new(personToadd.FirstName, personToadd.MiddleName, personToadd.LastName,
                       personToadd.Gender, personToadd.Dob, personToadd.Photo,
                       personToadd.Boid);
                    person.AddRelative(AddPerson, relationType, p.Nominee);
                }
                else
                {
                    // var relativeToUpdate = personRelatives.FirstOrDefault(x => x.Id == p.Id);
                    var relativeToUpdate = relativeRepo
                        .GetAll(x => x.Id == p.Id, null, rel => rel.Relative, rel => rel.Relative.Documents)
                        .Single();
                    var relationType = relationTypeRepo.GetById(p.RelationTypeId);
                    if (relationType == null || relativeToUpdate == null)
                        return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
                    DirtyPerson? AddPerson = new(personToadd.FirstName, personToadd.MiddleName, personToadd.LastName,
                       personToadd.Gender, personToadd.Dob, personToadd.Photo,
                       personToadd.Boid);

                    relativeToUpdate.UpdatePersonRelative(AddPerson, relationType, p.Nominee);
                    relativeToUpdate.Relative.UpdatePerson(AddPerson.FirstName, AddPerson.MiddleName, AddPerson.LastName,
                    AddPerson.Gender, AddPerson.Dob, AddPerson.Photo, AddPerson.Boid);
                }
            }
            await _unitOfWork.SaveChangesAsync();
            var viewModel = _mapper.Map<PersonQueryViewModel>(person);
            return Response<PersonQueryViewModel>.SuccessResponse(viewModel, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
