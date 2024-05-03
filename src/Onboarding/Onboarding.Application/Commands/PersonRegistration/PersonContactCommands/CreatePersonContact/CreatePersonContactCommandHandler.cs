namespace Onboarding.Application.Commands.PersonRegistration.PersonContactCommands.CreatePersonContact;
public class CreatePersonContactCommandHandler:IRequestHandler<CreatePersonContactCommand, Response<ContactQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreatePersonContactCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<ContactQueryViewModel>> Handle(CreatePersonContactCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var contactRepo = _unitOfWork.Repository<DirtyPersonContact>();
            var countryRepo = _unitOfWork.Repository<Country>(); 

            var country = countryRepo.GetById(request.CountryId);
            if (country == null)
            {
                return Response<ContactQueryViewModel>.FailureResponse(Errors.NotFound);
            }

            DirtyPersonContact? entity = new(request.SeqNo, request.ContactType, request.ContactValue, country);
            await contactRepo.InsertAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<ContactQueryViewModel>(entity);
            return Response<ContactQueryViewModel>.SuccessResponse(view, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<ContactQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }

}
