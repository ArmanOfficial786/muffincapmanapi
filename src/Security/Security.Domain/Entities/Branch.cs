namespace Security.Domain.Entities;

public class Branch {
    public int Id { get; set; }
    public string EngName { get; set; }
    public string NepName { get; set; }
    public string EngAddress { get; set; }
    public string NepAddress { get; set; }
    public Agent Agent { get; set; }

    public Branch(string engName, string nepName, string engAddress, string nepAddress, Agent agent)
    {
        EngName = engName;
        NepName = nepName;
        EngAddress = engAddress;
        NepAddress = nepAddress;
        Agent = agent;
    }
}
