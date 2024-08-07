using MutualFund.Application.ViewModels.SchemeViewModels;
using Security.Domain.Entities;
using Shared.Domain.Constants;

namespace MutualFund.Application.Commands.SchemeCommands.CreateScheme;

public class CreateSchemeHandler : IRequestHandler<CreateSchemeCommand, Response<SchemeViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateSchemeHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<SchemeViewModel>> Handle(CreateSchemeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var companyRepo = _unitOfWork.Repository<Company>();
            var companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();

            var company = (await companyRepo.GetSingleOrDefaultAsync(x => x.Id == companyId, false, cancellationToken))!;
            var repo = _unitOfWork.Repository<Scheme>();
            if (repo == null)
            {
                return Response<SchemeViewModel>.FailureResponse(Errors.NotFound);
            }

            Scheme entity = new(company, request.schemeNameEng, request.addressEng1, request.addressEng2, request.phoneNumberEng, request.schemeNameNp, request.addressNp1, request.addressNp2, request.phoneNumberNp, request.Pan, request.email, request.image);
            _ = await repo.InsertAsync(entity);
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            var resp = _mapper.Map<SchemeViewModel>(entity);
            return Response<SchemeViewModel>.SuccessResponse(resp, Messages.SavedSuccessfully);
        }

        catch (Exception ex)
        {
            return Response<SchemeViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
