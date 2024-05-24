using Security.Domain.Entities;
using Shared.Application.Interfaces;
using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Commands.LookupCommands.InstitutionDesignationCommand.CreateInstitutionDesignation;
public class CreateInstitutionDesignationCommandHandler : IRequestHandler<CreateInstitutionDesignationCommand, Response<InstitutionDesignationViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateInstitutionDesignationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<InstitutionDesignationViewModel>> Handle(CreateInstitutionDesignationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<InstitutionDesignation>();
            var companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();
            var companyRepo = _unitOfWork.Repository<Company>();
            var company = (await companyRepo.GetSingleOrDefaultAsync(x => x.Id == companyId, false, cancellationToken))!;
            InstitutionDesignation entity = new(company, request.NameEng, request.NameAlt, request.Description);
            await repo.InsertAsync(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var resp = _mapper.Map<InstitutionDesignationViewModel>(entity);
            return Response<InstitutionDesignationViewModel>.SuccessResponse(resp, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<InstitutionDesignationViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
