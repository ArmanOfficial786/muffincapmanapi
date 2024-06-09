namespace Onboarding.Application.Queries.Person.PersonRelative;
public class GetPersonRelativeByPersonIdQueryHandler : IRequestHandler<GetPersonRelativeByPersonIdQuery, Response<List<RelativeQueryViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetPersonRelativeByPersonIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<List<RelativeQueryViewModel>>> Handle(GetPersonRelativeByPersonIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var relativeRepo = _unitOfWork.Repository<DirtyPersonRelative>();
            var personRepo = _unitOfWork.Repository<DirtyPerson>();
            var person = personRepo.GetAll(x => x.Id == request.personId, null, x => x.Relatives).FirstOrDefault();
            if (person == null)
            {
                return Response<List<RelativeQueryViewModel>>.FailureResponse(Errors.NotFound);
            }
            var relative = person.Relatives;
            foreach (var relativeItem in relative)
            {
                var realativeDetail = relativeRepo.GetAll(null, null, x => x.Relative, x => x.Relative.Addresses,
                    x => x.Relative.Contacts, x => x.Relative.Documents, x => x.Relative.Occupations).FirstOrDefault();

                await Task.Delay(0);
            }
            var relativeVM = _mapper.Map<List<RelativeQueryViewModel>>(relative);
            return Response<List<RelativeQueryViewModel>>.SuccessResponse(relativeVM);
        }
        catch (Exception ex)
        {
            return Response<List<RelativeQueryViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
