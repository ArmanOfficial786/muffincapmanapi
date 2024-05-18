namespace Onboarding.Application.Queries.Person.PersonAddress.GetPersonAddressById;
public class GetPersonAddressByIdQueryHandlelr : IRequestHandler<GetPersonAddressByIdQuery, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetPersonAddressByIdQueryHandlelr(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(GetPersonAddressByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();
            var addressRepo = _unitOfWork.Repository<DirtyPersonAddress>();
#pragma warning disable CS8602
            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.submissionNo && x.ToDate == null, null, x => x.Person, x => x.Person.Addresses)
                .FirstOrDefault();
            if (userReg == null || userReg.Person == null || userReg.Person.Addresses == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            var view = _mapper.Map<PersonQueryViewModel>(userReg.Person);
            await Task.Delay(0, cancellationToken);
            return Response<PersonQueryViewModel>.SuccessResponse(view);
        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
