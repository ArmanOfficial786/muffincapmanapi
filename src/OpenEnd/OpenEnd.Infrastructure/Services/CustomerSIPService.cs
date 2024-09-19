namespace OpenEnd.Infrastructure.Services;

public class CustomerSIPService : ICustomerSIPService
{
    private readonly DbContext _context;
    private readonly IMapper _mapper;

    public CustomerSIPService(MuffinsCapmanDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<CustomerSIPViewModel>> GetSIPs(
        Guid customerId,
        CancellationToken cancellationToken
    )
    {
        var list = await _context
            .Set<Customer>()
            .Where(c => c.Id == customerId)
            .Include(c => c.Schemes)
            .ThenInclude(s => s.CustomerSIPs)
            .SelectMany(c => c.Schemes.SelectMany(s => s.CustomerSIPs))
            .ProjectTo<CustomerSIPViewModel>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
        return list;
    }

    public async Task<CustomerSIPViewModel?> GetSIP(Guid id, CancellationToken cancellationToken)
    {
        var sip = await _context
            .Set<CustomerSIP>()
            .Where(c => c.Id == id)
            .ProjectTo<CustomerSIPViewModel>(_mapper.ConfigurationProvider)
            .SingleOrDefaultAsync(cancellationToken);
        return sip;
    }

    public async Task<List<SIPInstallmentViewModel>> GetInstallments(
        Guid sipId,
        CancellationToken cancellationToken
    )
    {
        var sip = await GetSIPWithUnpaidInstallments(sipId, cancellationToken);
        if (sip == null)
            return [];
        var installments = sip.Installments;

        sip.AddRemainingInstallments();

        await _context.SaveChangesAsync();

        return _mapper.Map<List<SIPInstallmentViewModel>>(sip.Installments);
    }

    public async Task<CustomerSIP?> GetSIPWithUnpaidInstallments(
        Guid sipId,
        CancellationToken cancellationToken
    )
    {
        var firstUnpaidInstallment = await _context
            .Set<SIPInstallment>()
            .Where(i =>
                i.SIP.Id == sipId
                && (i.installmentStatus == InstallmentStatus.Unpaid
                    || i.installmentStatus == InstallmentStatus.Pending)
            )
            .OrderBy(i => i.InstallmentDate)
            .FirstOrDefaultAsync();

        if (firstUnpaidInstallment == null)
        {
            var lastInstallment = await _context
                .Set<SIPInstallment>()
                .Where(i => i.SIP.Id == sipId) // Assuming you have a foreign key relation to filter by CustomerSIP
                .MaxAsync(i => (DateOnly?)i.InstallmentDate);
            return await _context
                .Set<CustomerSIP>()
                .Where(sip => sip.Id == sipId)
                .Include(sip => sip.Installments.Where(i => i.InstallmentDate == lastInstallment))
                    .ThenInclude(i => i.SIPAmendment)
                .Include(sip => sip.Installments.Where(i => i.InstallmentDate == lastInstallment))
                .ThenInclude(i => i.TransactionDetail)
                .ThenInclude(td => td!.Transaction)
                .ThenInclude(t => t.Payments)
                .Include(sip => sip.Amendments)
                .SingleOrDefaultAsync(cancellationToken);
        }
        else
            return await _context
                .Set<CustomerSIP>()
                .Where(sip => sip.Id == sipId)
                .Include(sip =>
                    sip.Installments.Where(i =>
                        i.InstallmentDate >= firstUnpaidInstallment.InstallmentDate
                    )
                )
                .ThenInclude(i => i.TransactionDetail)
                .ThenInclude(td => td!.Transaction)
                .ThenInclude(t => t.Payments)
                .Include(sip => sip.Amendments)
                .SingleOrDefaultAsync(cancellationToken);
    }
}
