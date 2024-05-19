namespace Onboarding.Application.Commands.UserRegistrationCommands.SubmitUserRegistration;
public record SubmitUserRegistrationCommand : IRequest<Response<UserRegistrationQueryViewModel>>
{
    public long SubmissionNo { get; set; } 
    public SubmitUserRegistrationCommand(long submissionNo)
    {
        SubmissionNo = submissionNo; 
    }

}
