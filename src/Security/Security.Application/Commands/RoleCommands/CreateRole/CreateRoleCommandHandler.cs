using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Security.Application.ViewModels;
using Security.Domain.Entities;
using Shared.Application.Interfaces;
using Shared.Domain.Constants;
using Shared.Domain.DTOs;

namespace Security.Application.Commands.RoleCommands.CreateRole;
public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, Response<RoleViewModel>>
{
    private readonly RoleManager<Role> _roleManager;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateRoleCommandHandler(RoleManager<Role> roleManager, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _roleManager = roleManager;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<RoleViewModel>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        Role? existingRole = await _roleManager.FindByNameAsync(request.Name);
        if (existingRole != null)
        {
            return Response<RoleViewModel>.FailureResponse(Errors.RoleExists);
        }

        Role entity = new(request.Name, request.Desc);

        var branchRepo = _unitOfWork.Repository<Branch>();

        var branches = branchRepo.GetAll(e => request.Branches.Contains(e.Id))
                                .ToList();

        foreach (Branch branch in branches)
        {
            entity.AddToBranch(branch);
        }

        var agentRepo = _unitOfWork.Repository<Agent>();
        var agents = agentRepo.GetAll(e => request.Agents.Contains(e.Id)).ToList();
        foreach (Agent agent in agents)
        {
            entity.AddAgentToRole(agent);
        }

        var roleModulePermissionRepo = _unitOfWork.Repository<RoleModulePermission>();
        var roleModulePermissions = roleModulePermissionRepo.GetAll(e => request.Permissions.Contains(e.ModulePermissionId)).ToList();
        foreach(RoleModulePermission per in roleModulePermissions)
        {
            entity.AddRoleModulePermission(per);
        }

        await _roleManager.CreateAsync(entity);

        RoleViewModel createdRole = _mapper.Map<RoleViewModel>(entity);

        return Response<RoleViewModel>.SuccessResponse(createdRole);
    }
}
