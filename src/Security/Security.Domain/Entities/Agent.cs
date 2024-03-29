namespace Security.Domain.Entities;

public class Agent {
    public int Id { get; set; }
    public string EngName { get; set; }
    public string NepName { get; set; }
    public string EngAddress { get; set; }
    public string NepAddress { get; set; }
    public string Pan { get; set; }
    public string RegNo { get; set; }
    public bool IsParent { get; set; }
    public List<Branch> Branches { get; set; } = new List<Branch>();

    public Agent(string engName, string nepName, string engAddress, string nepAddress, string pan, string regNo)
    {
        EngName = engName;
        NepName = nepName;
        Pan = pan;
        EngAddress = engAddress;
        NepAddress = nepAddress;
        RegNo = regNo;
    }
}
