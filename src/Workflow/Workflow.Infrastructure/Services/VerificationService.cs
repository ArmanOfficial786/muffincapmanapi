using Microsoft.EntityFrameworkCore;
using Onboarding.Domain.Entities;
using Security.Domain.Entities;
using Security.Domain.Enums;
using Shared.Application.Interfaces;
using Shared.Infrastructure.Data;
using Workflow.Application.Interfaces;
using Workflow.Application.ViewModels;
using Workflow.Domain.Entities.Request;
using Workflow.Domain.Entities.Setup;

namespace Workflow.Infrastructure.Services;
public class VerificationService : IVerificationService
{
    private readonly DbContext _context;
    private readonly ICurrentUserService _currentUserService;
    public VerificationService(MuffinsCapmanDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<List<VerificationModuleCountViewModel>> ModuleCount()
    {
        var userId = _currentUserService.UserId;

        // TODO: Fix User and Role Permission to view the data
        var modules =
            from wfSetup in _context.Set<WorkFlowSetup>()
            join request in _context.Set<ModuleRequest>() on wfSetup.Module equals request.Module
            let nextStep = request.Verifications.OrderByDescending(v => v.ActionDate)
                .Where(v => v.Action.NextStep.Users.Any(u => u.User.Id == userId && u.ToDate != null))
                .Select(v => v.Action.NextStep)
                .FirstOrDefault() ?? wfSetup.Steps.FirstOrDefault(s => s.Initial && s.Users.Any(u => u.User.Id == userId && u.ToDate != null))
            // where nextStep != null
            group request by wfSetup.Module into g
            select new VerificationModuleCountViewModel(
                g.Key.Id,
                g.Key.Name,
                g.Count()
            );

        return await modules.ToListAsync();
    }

    public async Task<List<VerificationListViewModel>> VerificationList(Guid moduleId)
    {
        var userId = _currentUserService.UserId;

        /*
        var allowedStepsQuery = (
            from setup in _context.Set<WorkFlowSetup>()
            from step in setup.Steps
            from stepUser in step.Users
            where stepUser.User.Id == userId
                && stepUser.ToDate == null
                && setup.Module.Id == moduleId
            select stepUser.Step.Id)
            .Union(
                from setup in _context.Set<WorkFlowSetup>()
                from step in setup.Steps
                from user in _context.Set<User>()
                from userRole in user.UserRoles
                from stepRole in step.Roles
                where userRole.Role == stepRole.Role
                where user.Id == userId
                    && stepRole.ToDate == null
                    && userRole.ToDate == null
                    && setup.Module.Id == moduleId
                select stepRole.Step.Id
            );
        */

        // var allowedSteps = await allowedStepsQuery.ToListAsync();

        var query =
            from req in _context.Set<ModuleRequest>()
            join setup in _context.Set<WorkFlowSetup>() on req.Module equals setup.Module
            where setup.ToDate == null
                && setup.Module.Id == moduleId
            from initialStep in setup.Steps
            where initialStep.Users.Any(u => u.ToDate == null && u.User.Id == userId)
            where initialStep.Initial
            let initActions = initialStep.Actions
            join ur in _context.Set<UserRegistration>().Include(x => x.Person).Include(x => x.Institution)
                on new { Mod = req.Module.Code, RefId = req.ReferenceId }
                    equals new { Mod = ModuleEnum.KYC, RefId = ur.Id } into userReg
            from ur in userReg.DefaultIfEmpty()
            let person = ur != null ? ur.Person : null
            let inst = ur != null ? ur.Institution : null
            let latestProcess = req.Verifications
                .OrderByDescending(v => v.ActionDate)
                .Select(v => new { v.Action.NextStep, v.Action })
                .FirstOrDefault()
            let nextActions = latestProcess.NextStep.Actions
            let nextStep = latestProcess != null ? latestProcess.NextStep : initialStep
            let actions = latestProcess != null ? nextActions : initActions
            let remarks = ur != null && ur.Person != null
                ? ur.Person!.FirstName
                : ur != null && ur.Institution != null
                    ? ur.Institution!.Name
                    : ""
            /*
            where (from us in _context.Set<StepUser>()
                   where us.User.Id == userId && us.ToDate == null
                   select us.Step.Id).Contains(nextStep.Id)
            */
            select new
            {
                req.Id,
                RefId = req.ReferenceId,
                SubNo = ur.SubmissionNo,
                NextStep = nextStep,
                Actions = actions,
                Remarks = remarks,
                Per = person,
                Inst = inst,
                UR = ur,
            };

        var list = await query.ToListAsync();
        return list.Select(req => new VerificationListViewModel(
            req.Id,
            req.RefId,
            req.SubNo,
            req.Remarks,
            req.Actions
                .Select(action => new ActionViewModel(
                    action.Id,
                    action.Name,
                    action.ActionType,
                    action.HasRemarks,
                    action.HasDocument
                )).ToList()
        )).ToList();
    }

    public async Task<VerificationListViewModel?> VerificationRequest(Guid requestId)
    {
        var userId = _currentUserService.UserId;

        /*
        var allowedStepsQuery = (
            from setup in _context.Set<WorkFlowSetup>()
            from step in setup.Steps
            from stepUser in step.Users
            where stepUser.User.Id == userId
                && stepUser.ToDate == null
                && setup.Module.Id == moduleId
            select stepUser.Step.Id)
            .Union(
                from setup in _context.Set<WorkFlowSetup>()
                from step in setup.Steps
                from user in _context.Set<User>()
                from userRole in user.UserRoles
                from stepRole in step.Roles
                where userRole.Role == stepRole.Role
                where user.Id == userId
                    && stepRole.ToDate == null
                    && userRole.ToDate == null
                    && setup.Module.Id == moduleId
                select stepRole.Step.Id
            );
        */

        // var allowedSteps = await allowedStepsQuery.ToListAsync();

        var query =
            from req in _context.Set<ModuleRequest>()
            where req.Id == requestId
            join setup in _context.Set<WorkFlowSetup>() on req.Module equals setup.Module
            from initialStep in setup.Steps
            where initialStep.Users.Any(u => u.ToDate == null && u.User.Id == userId)
            where initialStep.Initial
            let initActions = initialStep.Actions
            join ur in _context.Set<UserRegistration>().Include(x => x.Person).Include(x => x.Institution)
                on new { Mod = req.Module.Code, RefId = req.ReferenceId }
                    equals new { Mod = ModuleEnum.KYC, RefId = ur.Id } into userReg
            from ur in userReg.DefaultIfEmpty()
            let person = ur != null ? ur.Person : null
            let inst = ur != null ? ur.Institution : null
            let latestProcess = req.Verifications
                .OrderByDescending(v => v.ActionDate)
                .Select(v => new { v.Action.NextStep, v.Action })
                .FirstOrDefault()
            let nextActions = latestProcess.NextStep.Actions
            let nextStep = latestProcess != null ? latestProcess.NextStep : initialStep
            let actions = latestProcess != null ? nextActions : initActions
            let remarks = ur != null && ur.Person != null
                ? ur.Person!.FirstName
                : ur != null && ur.Institution != null
                    ? ur.Institution!.Name
                    : ""
            select new
            {
                req.Id,
                RefId = req.ReferenceId,
                SubNo = ur.SubmissionNo,
                NextStep = nextStep,
                Actions = actions,
                Remarks = remarks,
                Per = person,
                Inst = inst,
                UR = ur,
            };

        var request = await query.SingleOrDefaultAsync()!;
        if (request == null)
        {
            return null;
        }
        return new VerificationListViewModel(
            request.Id,
            request.RefId,
            request.SubNo,
            request.Remarks,
            request.Actions
                .Select(action => new ActionViewModel(
                    action.Id,
                    action.Name,
                    action.ActionType,
                    action.HasRemarks,
                    action.HasDocument
                )).ToList()
       ); 
    }
}
