namespace Shared.Domain.Entities.LookupEntities;

public class InstitutionDesignation : BaseLookup
{
    [MaxLength(1000)]
    public string? Description { get; set; }
}
