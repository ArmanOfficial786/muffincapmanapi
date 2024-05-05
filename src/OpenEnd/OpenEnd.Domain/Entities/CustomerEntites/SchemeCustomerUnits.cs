using Security.Domain.Entities.BaseEntities;

namespace OpenEnd.Domain.Entities.CustomerEntites;
public class SchemeCustomerUnits : AuditableEntity
{
    public SchemeCustomer SchemeCustomer { get; private set; }
    public decimal UnitsPurchased { get; private set; }
    public decimal AvailableUnits { get; private set; }
    public DateOnly PurchaseDate { get; private set; }
    public decimal PurchaseAmount { get; private set; }

    public SchemeCustomerUnits(SchemeCustomer schemeCustomer, decimal unitsPurchased, decimal availableUnits, DateOnly purchaseDate, decimal purchaseAmount)
    {
        SchemeCustomer = schemeCustomer;
        UnitsPurchased = unitsPurchased;
        AvailableUnits = availableUnits;
        PurchaseDate = purchaseDate;
        PurchaseAmount = purchaseAmount;
    }

#pragma warning disable CS8618

    private SchemeCustomerUnits() { }
}

