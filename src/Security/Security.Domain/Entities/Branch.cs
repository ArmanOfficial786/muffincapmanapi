namespace Security.Domain.Entities;

public class Branch(string engName, string nepName, string engAddress, string nepAddress, Agent agent)
{
    public int Id { get; set; }
    public string EngName { get; set; } = engName;
    public string NepName { get; set; } = nepName;
    public string EngAddress { get; set; } = engAddress;
    public string NepAddress { get; set; } = nepAddress;
    public Agent Agent { get; set; } = agent;
}
