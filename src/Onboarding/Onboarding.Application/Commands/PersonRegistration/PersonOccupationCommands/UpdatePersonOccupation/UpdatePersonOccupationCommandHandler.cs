using Onboarding.Application.Commands.PersonRegistration.PersonOccupationCommands.CreatePersonOccupation;
using Onboarding.Application.Commands.PersonRegistration.PersonOccupationCommands.DeletePersonOccupation;

namespace Onboarding.Application.Commands.PersonRegistration.PersonOccupationCommands.UpdatePersonOccupation;
public class UpdatePersonOccupationCommandHandler : IRequestHandler<UpdatePersonOccupationCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ISender _sender;
    public UpdatePersonOccupationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ISender sender)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _sender = sender;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(UpdatePersonOccupationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var personOccupationRepo = _unitOfWork.Repository<DirtyPersonOccupation>();
            var occupationRepo = _unitOfWork.Repository<OccupationType>();
            var userRepo = _unitOfWork.Repository<UserRegistration>();
#pragma warning disable CS8602
            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Person, x => x.Person.Occupations)
                .FirstOrDefault();

            if (userReg == null || userReg.Person == null || userReg.Person.Contacts == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);

            if (request.Occupations.Count == 0)
            {
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            var personOccupations = userReg.Person.Occupations;
            var reqIds = request.Occupations.Select(x => x.Id);
            var occupationToDelete = personOccupations.Where(x => !reqIds.Contains(x.Id));
            if (occupationToDelete != null)
            {
                foreach (var occupation in occupationToDelete)
                {
                    await _sender.Send(new DeletePersonOccupationCommand(occupation.Id));
                }
            }

            foreach (var occupation in request.Occupations)
            {
                if (occupation.Id == null)
                {
                    var addOccupation = new List<PersonOccupationModel>
                    {
                        new PersonOccupationModel(0, occupation.AnnualIncome, occupation.OccupationTypeId)
                    };
                }
                var occupationToUpdate = personOccupations.FirstOrDefault(x => x.Id == occupation.Id);
                var occupationType = occupationRepo.GetById(occupation.OccupationTypeId);
                if (occupationToUpdate == null || occupationType == null)
                {
                    return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
                }
                occupationToUpdate.UpdatePersonOccupation(0, occupation.AnnualIncome, occupationType);
            }
            var person = userReg.Person;
            await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<PersonQueryViewModel>(person);
            return Response<PersonQueryViewModel>.SuccessResponse(view, Messages.UpdatedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
