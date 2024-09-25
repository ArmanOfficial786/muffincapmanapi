using Security.Domain.Events;

namespace Workflow.Application.EventHandlers;

public class SeedWorkflowEventHandler : INotificationHandler<SeedWorkflowEvent>
{
    private readonly IUnitOfWork _unitOfWork;

    public SeedWorkflowEventHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(SeedWorkflowEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            var moduleRepo = _unitOfWork.Repository<Module>();
            var setupRepo = _unitOfWork.Repository<WorkFlowSetup>();

            List<Module> modules = moduleRepo
                .GetAll(x => notification.Modules.Contains(x.Code))
                .ToList();

            foreach (var module in modules)
            {
                WorkFlowSetup setup = new(module);
                WorkFlowStep submittedStep = new(1, "Submitted", true, false);
                WorkFlowStep verifiedStep = new(2, "Verified", false, true);
                WorkFlowStep rejectedStep = new(2, "Rejected", false, true);

                WorkFlowStepAction verifyAction =
                    new("Verify", true, false, verifiedStep, ActionType.Approve);
                WorkFlowStepAction rejectAction =
                    new("Reject", true, false, rejectedStep, ActionType.Reject);

                submittedStep.AddAction(verifyAction);
                submittedStep.AddAction(rejectAction);

                StepUser user = new(submittedStep, notification.User);
                submittedStep.AddUser(user);

                setup.AddStep(submittedStep);
                setup.AddStep(verifiedStep);
                setup.AddStep(rejectedStep);

                setupRepo.Insert(setup);
            }
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            throw;
        }
    }
}
