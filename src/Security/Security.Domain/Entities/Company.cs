namespace Security.Domain.Entities;

public class Company {
    public int Id { get; set; }
    public string EngName { get; set; }
    public string NepName { get; set; }
    public string EngAddress { get; set; }
    public string NepAddress { get; set; }
    public string Phone1 { get; set; }
    public string Phone2 { get; set; }
    public string Email { get; set; }
    public string Pan { get; set; }
    public string RegNo { get; set; }
    public string Url { get; set; }
    public List<Agent> Agents { get; set; } = new List<Agent>();

    public Company(string engName,
                   string nepName,
                   string engAddress,
                   string nepAddress,
                   string phone1,
                   string phone2,
                   string email,
                   string url,
                   string pan,
                   string regNo)
    {
        EngName = engName;
        NepName = nepName;
        Pan = pan;
        EngAddress = engAddress;
        NepAddress = nepAddress;
        Phone1 = phone1;
        Phone2 = phone2;
        Email = email;
        Url = url;
        RegNo = regNo;
    }
}
