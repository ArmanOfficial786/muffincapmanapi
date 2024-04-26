using AutoMapper;

namespace Security.Application.Commands.CompanyRoleCommands.CreateCompanyRole;
public class CreateCompanyRoleCommandHandler : IRequestHandler<CreateCompanyRoleCommand, Response<RoleViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateCompanyRoleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<RoleViewModel>> Handle(CreateCompanyRoleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            Role roleEntity = new(request.Name, request.Desc);
            CompanyRole entity = new(roleEntity);

            var companyRoleRepo = _unitOfWork.Repository<CompanyRole>();
            companyRoleRepo.Insert(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Response<RoleViewModel>.SuccessResponse(_mapper.Map<RoleViewModel>(entity.Role));
        }
        catch (Exception ex)
        {
            return Response<RoleViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
