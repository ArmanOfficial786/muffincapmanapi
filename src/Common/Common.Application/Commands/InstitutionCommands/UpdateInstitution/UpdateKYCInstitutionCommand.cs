namespace Common.Application.Commands.InstitutionCommands.UpdateInstitution;
public record UpdateKYCInstitutionCommand : IRequest<Response<InstitutionQueryViewModel>>
{
    public string Name { get; set; }
    public string Boid { get; set; }
    public string TelNo { get; set; }
    public string Pan { get; set; }

    public UpdateKYCInstitutionCommand(string name, string boid, string telNo, string pan)
    {
        Name = name;
        Boid = boid;
        TelNo = telNo;
        Pan = pan;
    }
}
