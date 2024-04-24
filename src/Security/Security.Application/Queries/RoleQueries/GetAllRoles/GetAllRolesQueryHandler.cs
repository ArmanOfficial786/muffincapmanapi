using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Security.Application.ViewModels;
using Security.Domain.Entities;
using Shared.Domain.Constants;
using Shared.Domain.DTOs;

namespace Security.Application.Queries.RoleQueries.GetAllRoles;
public class GetAllRolesQueryHandler : IRequestHandler<GetAllRolesQuery, Response<List<RoleViewModel>>>
{
    private readonly RoleManager<Role> _roleManager;
    private readonly IMapper _mapper;

    public GetAllRolesQueryHandler(RoleManager<Role> roleManager, IMapper mapper)
    {
        _roleManager = roleManager;
        _mapper = mapper;
    }

    public async Task<Response<List<RoleViewModel>>> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(0, cancellationToken);
            List<Role> roles = _roleManager.Roles.ToList();
            return Response<List<RoleViewModel>>.SuccessResponse(_mapper.Map<List<RoleViewModel>>(roles));
        }
        catch (Exception ex)
        {
            return Response<List<RoleViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
