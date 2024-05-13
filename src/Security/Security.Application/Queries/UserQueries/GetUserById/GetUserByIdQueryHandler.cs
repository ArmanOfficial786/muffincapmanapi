using AutoMapper;

namespace Security.Application.Queries.UserQueries.GetUserById;
public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Response<UserViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetUserByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Response<UserViewModel>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<User>();
            var branchRoleRepo = _unitOfWork.Repository<BranchRole>();
            UserViewModel? user = await userRepo
                .GetSingleOrDefaultAsync<UserViewModel>(x => x.Id == request.Id, true, cancellationToken);
            if (user == null)
            {
                return Response<UserViewModel>.FailureResponse(Errors.NotFound);
            }

            List<BranchRole> branchRoles = branchRoleRepo.GetAll(x => user.RoleList.Select(r => r.Id).Contains(x.Role.Id), null, x => x.Role).ToList();
            foreach (var role in user.RoleList)
            {
                role.Id = branchRoles.Single(x => x.Role.Id == role.Id).Id;
            }

            user.RoleList = user.RoleList.Where(x => x.ToDate == null).ToList();

            return Response<UserViewModel>.SuccessResponse(user);
        }
        catch (Exception ex)
        {
            return Response<UserViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
