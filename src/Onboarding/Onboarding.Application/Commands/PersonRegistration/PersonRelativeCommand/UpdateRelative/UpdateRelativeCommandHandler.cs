using Common.Application.Queries.Common.ViewModels;
using Common.Domain.Entities.PersonEntities;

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
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Person, x => x.Person.Relatives, x => x.Person.Addresses)
                .FirstOrDefault();
            if (userReg == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            var person = userReg.Person;
            foreach (var p in request.Persons)
            {
                var personToadd = p.Person;
                if (p.Id == null)
                {
                    var personList = new List<personModel>
                    {
                        new personModel(personToadd,p.RelationTypeId,p.Nominee)
                    };
                    await _sender.Send(new CreatePersonRelativeCommand(request.SubmissionNo, personList));
                }
                else
                { 
                    var relationType = relationTypeRepo.GetById(p.RelationTypeId);
                    //if (relationType == null || person == null || personToUpdate == null)
                    //    return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
                    //personToUpdate.UpdatePerson(personToadd.FirstName, personToadd.MiddleName, personToadd.LastName,
                    //personToadd.Gender, personToadd.Dob, personToadd.Photo,
                    //personToadd.Boid);
                    //relativeToUpdate.UpdatePersonRelative(personToUpdate, relationType, p.Nominee); 
                }
                //Address
                foreach (var address in personToadd.Addresses)
                {
                    var address_ = person.Addresses;

                    var personToUpdate = address_.FirstOrDefault(x => x.Id == person.Id);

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
