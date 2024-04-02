namespace Security.Domain.Entities;

public class Company(string engName,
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
    public int Id { get; set; }
    public string EngName { get; set; } = engName;
    public string NepName { get; set; } = nepName;
    public string EngAddress { get; set; } = engAddress;
    public string NepAddress { get; set; } = nepAddress;
    public string Phone1 { get; set; } = phone1;
    public string Phone2 { get; set; } = phone2;
    public string Email { get; set; } = email;
    public string Pan { get; set; } = pan;
    public string RegNo { get; set; } = regNo;
    public string Url { get; set; } = url;
    public List<Agent> Agents { get; set; } = [];
}
