using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Security.Application.ViewModels;
using Security.Domain.Entities;
using Shared.Application.Interfaces;
using Shared.Domain.Constants;
using Shared.Domain.DTOs;

namespace Security.Application.Commands.RoleCommands.CreateRole;
public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, Response<RoleVM>>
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

    public async Task<Response<RoleVM>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        Role? existingRole = await _roleManager.FindByNameAsync(request.Name);
        if (existingRole != null)
        {
            return Response<RoleVM>.FailureResponse(Errors.RoleExists);
        }

        Role entity = new(request.Name, request.Desc);

        var branchRepo = _unitOfWork.Repository<Branch>();

        var branches = branchRepo.GetAll(e => request.Branches.Contains(e.Id))
                                .ToList();

        foreach (Branch branch in branches)
        {
            entity.AddToBranch(branch);
        }

        await _roleManager.CreateAsync(entity);

        RoleVM createdRole = _mapper.Map<RoleVM>(entity);

        return Response<RoleVM>.SuccessResponse(createdRole);
    }
}
