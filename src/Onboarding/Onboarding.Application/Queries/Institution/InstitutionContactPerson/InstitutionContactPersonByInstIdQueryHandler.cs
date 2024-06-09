namespace Onboarding.Application.Queries.Institution.InstitutionContactPerson;
internal class InstitutionContactPersonByInstIdQueryHandler : IRequestHandler<InstitutionContactPersonByInstIdQuery, Response<List<InstitutionContactPersonViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public InstitutionContactPersonByInstIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<List<InstitutionContactPersonViewModel>>> Handle(InstitutionContactPersonByInstIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var contactPersonRepo = _unitOfWork.Repository<DirtyInstitutionContactPerson>();
            var institutionRepo = _unitOfWork.Repository<DirtyInstitution>();
            var institution = institutionRepo.GetAll(x => x.Id == request.InsitutionId, null, x => x.InstitutionContactPersons).FirstOrDefault();
            if (institution == null)
            {
                return Response<List<InstitutionContactPersonViewModel>>.FailureResponse(Errors.NotFound);
            }
            var persons = institution.InstitutionContactPersons;
            foreach (var person in persons)
            {
                var personDetail = contactPersonRepo.GetAll(null, null, x => x.Person, x => x.Person.Addresses,
                    x => x.Person.Contacts, x => x.Person.Documents, x => x.Person.Occupations).FirstOrDefault();

                await Task.Delay(0);
            }
            var personVM = _mapper.Map<List<InstitutionContactPersonViewModel>>(persons);
            return Response<List<InstitutionContactPersonViewModel>>.SuccessResponse(personVM);
        }
        catch (Exception ex)
        {
            return Response<List<InstitutionContactPersonViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
