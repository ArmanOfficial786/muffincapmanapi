using Common.Application.ViewModel;

namespace Common.Application.Commands.PersonCommands.UpdatePersonOccupations;
public class UpdateKYCPersonOccupationCommandHandler : IRequestHandler<UpdateKYCPersonOccupationCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;
    public UpdateKYCPersonOccupationCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper
    )
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }
    public async Task<Response<PersonQueryViewModel>> Handle(UpdateKYCPersonOccupationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var customerRepo = _unitOfWork.Repository<CustomerUser>();
            var occupationRepo = _unitOfWork.Repository<OccupationType>();

            var customerId = _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();

            var customerUser = customerRepo
                .GetAll(x => x.Customer.Id == customerId, null, x => x.Customer.Person!.Occupations)
                .SingleOrDefault();
            if (customerUser == null || customerUser.Customer.Person == null || customerUser.Customer.Person.Occupations == null)
            {
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            for (int i = 0; i < customerUser.Customer.Person.Occupations.Count; i++)
            {
                KYCOccupationViewModel? requestOccupation = request.Occupations.SingleOrDefault(o => o.Id == customerUser.Customer.Person.Occupations.ElementAt(i).Id);
                if (requestOccupation == null)
                {
                    customerUser.Customer.Person.Occupations
                    .ElementAt(i)
                    .Terminate();
                }
                else
                {
                    customerUser.Customer.Person.Occupations
                    .ElementAt(i)
                    .UpdatePersonOccupation(
                        requestOccupation.SeqNo,
                        requestOccupation.AnnualIncome,
                        await occupationRepo.GetSingleOrDefaultAsync(o => o.Id == requestOccupation.OccupationTypeId, false, cancellationToken)
                    );
                }
            }
            IEnumerable<KYCOccupationViewModel>? occupationsToAdd = request.Occupations.Where(o => o.Id == null);
            foreach (KYCOccupationViewModel occ in occupationsToAdd)
            {
                customerUser.Customer.Person.AddOccupation(
                    new PersonOccupation(occ.SeqNo, occ.AnnualIncome, await occupationRepo.GetSingleOrDefaultAsync(o => o.Id == occ.OccupationTypeId, false, cancellationToken))
                );
            }
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<PersonQueryViewModel>.SuccessResponse(
                _mapper.Map<PersonQueryViewModel>(customerUser!.Customer.Person),
                Messages.UpdatedSuccessfully
            );
        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
