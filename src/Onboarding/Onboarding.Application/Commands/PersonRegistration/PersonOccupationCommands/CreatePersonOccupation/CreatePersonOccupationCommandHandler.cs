namespace Onboarding.Application.Commands.PersonRegistration.PersonOccupationCommands.CreatePersonOccupation;
public class CreatePersonOccupationCommandHandler : IRequestHandler<CreatePersonOccupationCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreatePersonOccupationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(CreatePersonOccupationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var personOccupationRepo = _unitOfWork.Repository<DirtyPersonOccupation>();
            var occupationRepo = _unitOfWork.Repository<OccupationType>();
            var userRepo = _unitOfWork.Repository<UserRegistration>();
#pragma warning disable CS8602
            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Person, x => x.Person.Occupations).FirstOrDefault();

            if (userReg == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            else if (userReg.Person == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            var person = userReg.Person;

            if (request.Occupations.Count == 0)
            {
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            foreach (var occupation in request.Occupations)
            {
                var occupationType = occupationRepo.GetById(occupation.OccupationTypeId);
                if (occupationType == null)
                {
                    return Response<PersonQueryViewModel>.FailureResponse(Errors.InvalidOccupation);
                }
                DirtyPersonOccupation occupationDetail = new(occupation.SeqNo, occupation.AnnualIncome, occupationType);
                person.AddOccupation(occupationDetail);
            }
            _ = await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<PersonQueryViewModel>(person);
            return Response<PersonQueryViewModel>.SuccessResponse(view, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }

}
