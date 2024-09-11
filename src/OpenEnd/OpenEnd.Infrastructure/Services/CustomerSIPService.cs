using OpenEnd.Domain.Entities.SIPEntities;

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

    public async Task<List<CustomerSIPViewModel>> GetSIPs(Guid customerId, CancellationToken cancellationToken)
    {
        var list = await _context.Set<Customer>()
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
        var sip = await _context.Set<CustomerSIP>()
            .Where(c => c.Id == id)
            .ProjectTo<CustomerSIPViewModel>(_mapper.ConfigurationProvider)
            .SingleOrDefaultAsync(cancellationToken);
        return sip;
    }

    public async Task<List<SIPInstallmentViewModel>> GetInstallments(Guid id, CancellationToken cancellationToken)
    {
        var intervals = await _context.Set<CustomerSIP>()
            .Where(c => c.Id == id)
            .Include(sip => sip.Installments)
                .ThenInclude(i => i.TransactionDetail)
                    .ThenInclude(td => td.Transaction)
                        .ThenInclude(t => t.Payments)
            .Include(sip => sip.Amendments)
            .Select(x => x.Installments)
            .ProjectTo<SIPInstallmentViewModel>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
        return intervals;
    }
}
