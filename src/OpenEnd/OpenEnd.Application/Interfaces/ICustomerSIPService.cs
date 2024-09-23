namespace OpenEnd.Application.Interfaces;

public interface ICustomerSIPService
{
    Task<List<CustomerSIPViewModel>> GetSIPs(Guid customerId, CancellationToken cancellationToken);
    Task<CustomerSIPViewModel?> GetSIP(Guid id, CancellationToken cancellationToken);
    Task<List<SIPInstallmentViewModel>> GetInstallments(
        Guid sipId,
        CancellationToken cancellationToken
    );
    Task<List<SIPAmendmentListViewModel>> GetAmendments(
        Guid sipId,
        CancellationToken cancellationToken
    );
}
