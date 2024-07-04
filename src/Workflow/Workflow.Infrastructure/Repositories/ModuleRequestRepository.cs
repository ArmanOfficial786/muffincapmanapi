using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Security.Domain.Entities;
using Shared.Application.Interfaces;
using Shared.Infrastructure.Data;
using Shared.Infrastructure.Repositories;
using Workflow.Application.ViewModels;
using Workflow.Domain.Entities.Request;
using Workflow.Domain.Entities.Setup;

namespace Workflow.Infrastructure.Repositories;

public class ModuleRequestRepository : GenericRepository<ModuleRequest>
{
    private readonly ICurrentUserService _currentUserService;
    public ModuleRequestRepository(MuffinsCapmanDbContext context, IConfigurationProvider mapperConfig, ICurrentUserService currentUserService) : base(context, mapperConfig)
    {
        _currentUserService = currentUserService;
    }

    public async Task<List<VerificationModuleCountViewModel>> ModuleCount()
    {
        var modules = 
            from wfSetup in context.Set<WorkFlowSetup>()
            from wfStep in wfSetup.Steps
            from stepUser in wfStep.Users
            from stepRole in wfStep.Roles
            from wfStepAction in wfStep.Actions
            join request in dbSet on wfSetup.Module equals request.Module
            from requestProcess in request.Verifications.DefaultIfEmpty()
            join user in context.Set<User>() on _currentUserService.UserId equals user.Id
            from userRole in user.UserRoles
            where (stepUser.User.Id == _currentUserService.UserId
                || stepRole.Role == userRole.Role)
                && (requestProcess == null || wfStep.Initial == true)
            group request by new { wfSetup.Module } into g
            select new
            {
                ModuleId = g.Key.Module.Id,
                ModuleName = g.Key.Module.Name,
                RequestCount = g.Count()
            };

        var result = await modules.ToListAsync();

        return default!;
    }
}
