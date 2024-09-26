using AutoMapper;

namespace Security.Application.Commands.AgentCommands.CreateAgent;
public class CreateAgentCommandHandler : IRequestHandler<CreateAgentCommand, Response<AgentViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public CreateAgentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<AgentViewModel>> Handle(CreateAgentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();
            var companyRepo = _unitOfWork.Repository<Company>();
            var company = (await companyRepo.GetSingleOrDefaultAsync(x => x.Id == companyId, false, cancellationToken))!;

            var companyRoleRepo = _unitOfWork.Repository<CompanyRole>();
            var role = companyRoleRepo.GetAll(x => x.Id == request.RoleId!, null, x => x.Role).SingleOrDefault();
            if (role == null)
            {
                return Response<AgentViewModel>.FailureResponse(Errors.RoleIsRequired);
            }
            Agent agent = new(request.EngName, request.NepName, request.EngAddress, request.NepAddress, request.Pan, request.RegNo, false, request.ReferralCode ?? "", role, company);
            company.AddAgent(agent);
            companyRepo.Update(company);
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            var createdAgent = _mapper.Map<AgentViewModel>(agent);
            return Response<AgentViewModel>.SuccessResponse(createdAgent, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<AgentViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
