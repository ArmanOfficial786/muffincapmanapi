namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionCommands.UpdateInstitution;
public class UpdateInstitutionCommand : IRequest<Response<InstitutionQueryViewModel>>
{
    public Guid Id { get; set; }
    public long SubmissionNo { get; set; }
    public string Name { get; set; }
    public string Boid { get; set; }
    public string? TelNo { get; set; }
    public string? Pan { get; set; }
    public UpdateInstitutionCommand(long submissionNo, string name, string boid, string? telNo, string? pan)
    {
        SubmissionNo = submissionNo;
        Name = name;
        Boid = boid;
        TelNo = telNo;
        Pan = pan;
    }
}
