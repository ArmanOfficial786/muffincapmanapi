using System.ComponentModel.DataAnnotations.Schema;
using Common.Domain.Enums;

namespace Common.Domain.Entities.InstitutionEntities;

public class InstitutionDesignation
{
    public int Id { get; set; }

    public string? NameEng { get; set; }

    public string? NameAlt { get; set; }

    public Status Status { get; set; }   

    private readonly List<InstitutionContactPersonInfo> _contactPersonInfos = new();
    [NotMapped]
    public IReadOnlyCollection<InstitutionContactPersonInfo> ContactPersonInfo => _contactPersonInfos.AsReadOnly();



    public InstitutionDesignation(int id, string? nameEng, string? nameAlt, Status status )
    {
        Id = id;
        NameEng = nameEng;
        NameAlt = nameAlt;
        Status = status; 
    }

    public void AddContactPersonInfos(InstitutionContactPersonInfo contactPersonInfo)
    {
        _contactPersonInfos.Add(contactPersonInfo);
    }
    public void RemoveContactPersonInfos(InstitutionContactPersonInfo contactPersonInfo)
    {
        contactPersonInfo.ToDate = DateTime.UtcNow; 
    }
}
