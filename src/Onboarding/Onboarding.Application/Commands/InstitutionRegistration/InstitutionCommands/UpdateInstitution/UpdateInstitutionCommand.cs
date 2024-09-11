namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionCommands.UpdateInstitution;
public class UpdateInstitutionCommand : IRequest<Response<InstitutionQueryViewModel>>
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Boid { get; set; }
    public string? TelNo { get; set; }
    public string? Pan { get; set; }
    public UpdateInstitutionCommand(Guid id, string name, string boid, string? telNo, string? pan)
    {
        Id = id;
        Name = name;
        Boid = boid;
        TelNo = telNo;
        Pan = pan;
    }
}
