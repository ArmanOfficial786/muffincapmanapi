namespace Onboarding.Infrastructure.Repositories;

public class UserRegistrationRepository : GenericRepository<UserRegistration>
{
    public UserRegistrationRepository(MuffinsCapmanDbContext context, IConfigurationProvider mapperConfig) : base(context, mapperConfig)
    {
    }

    public override async Task<UserRegistration?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
    {
        try
        {
            Guid Id = Guid.Parse(Convert.ToString(id)!);
            return await dbSet
                .Where(x => x.Id == Id)
                .Include(x => x.Person)
                    .ThenInclude(x => x!.Contacts)
                    .ThenInclude(x => x.Country)

                .Include(x => x.Person)
                    .ThenInclude(x => x!.Addresses)
                    .ThenInclude(x => x.Country)
                .Include(x => x.Person)
                    .ThenInclude(x => x!.Addresses)
                    .ThenInclude(x => x.Province)
                .Include(x => x.Person)
                    .ThenInclude(x => x!.Addresses)
                    .ThenInclude(x => x.Municipality)

                .Include(x => x.Person)
                    .ThenInclude(x => x!.Documents)
                    .ThenInclude(x => x.DocumentType)

                .Include(x => x.Person)
                    .ThenInclude(x => x!.Occupations)
                    .ThenInclude(x => x.Occupation)

                .Include(x => x.Person)
                    .ThenInclude(x => x!.Relatives)
                    .ThenInclude(x => x.RelationType)
                .Include(x => x.Person)
                    .ThenInclude(x => x!.Relatives)
                    .ThenInclude(x => x.Relative)
                    .ThenInclude(x => x.Documents)
                    .ThenInclude(x => x.DocumentType)

                .Include(x => x.Institution)
                    .ThenInclude(x => x!.InstitutionContacts)
                    .ThenInclude(x => x.Country)

                .Include(x => x.Institution)
                    .ThenInclude(x => x!.InstitutionAddresses)
                    .ThenInclude(x => x.Country)
                .Include(x => x.Institution)
                    .ThenInclude(x => x!.InstitutionAddresses)
                    .ThenInclude(x => x.Municipality)
                .Include(x => x.Institution)
                    .ThenInclude(x => x!.InstitutionAddresses)
                    .ThenInclude(x => x.Province)

                .Include(x => x.Institution)
                    .ThenInclude(x => x!.InstitutionDocuments)
                    .ThenInclude(x => x.DocumentType)

                .Include(x => x.Institution)
                    .ThenInclude(x => x!.InstitutionContactPersons)
                    .ThenInclude(x => x.Person)
                    .ThenInclude(x => x.Contacts)
                    .ThenInclude(x => x.Country)
                .Include(x => x.Institution)
                    .ThenInclude(x => x!.InstitutionContactPersons)
                    .ThenInclude(x => x.InstitutionDesignation)

                .Include(x => x.Scheme)
                    .SingleOrDefaultAsync();



        }
        catch (Exception)
        {
            throw new Exception("Invalid Id");
        }
    }
}
