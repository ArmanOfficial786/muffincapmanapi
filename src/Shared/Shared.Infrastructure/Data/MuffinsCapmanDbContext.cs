using System.Data;
using System.Data.Common;
using System.Reflection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Onboarding.Domain.Entities.PersonEntities;
using Shared.Application.Interfaces;
using Shared.Domain.Entities.AddressEntities;
using Shared.Domain.Entities.BaseEntities;
using Shared.Domain.Entities.LookupEntities;
using SecApplication = Security.Domain.Entities.Application;

namespace Shared.Infrastructure.Data;

public class MuffinsCapmanDbContext : IdentityDbContext<User, Role, Guid>,
                                      IDbContext
{
    private DbTransaction? _transaction;
    private readonly ICurrentUserService _currentUserService;

    public MuffinsCapmanDbContext(
        DbContextOptions<MuffinsCapmanDbContext> options,
        ICurrentUserService currentUserService
        ) : base(options)
    {
        _currentUserService = currentUserService;
    }

    #region Security
    public override DbSet<User> Users => Set<User>();
    public override DbSet<Role> Roles => Set<Role>();
    public DbSet<SecApplication> Applications => Set<SecApplication>();
    public DbSet<ModulePermission> ModulePermissions => Set<ModulePermission>();
    public DbSet<Security.Domain.Entities.Module> Modules => Set<Security.Domain.Entities.Module>();
    public DbSet<RoleModulePermission> RoleModulePermissions => Set<RoleModulePermission>();
    public DbSet<UserModulePermission> UserModulePermissions => Set<UserModulePermission>();
    public DbSet<UserStatus> UserStatuses => Set<UserStatus>();
    public DbSet<LoginLog> LoginLogs => Set<LoginLog>();
    #endregion

    #region Address
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Municipality> Municipalities => Set<Municipality>();
    public DbSet<Province> Provinces => Set<Province>();
    #endregion

    #region Lookup
    public DbSet<InstitutionDesignation> InstitutionDesignations => Set<InstitutionDesignation>();
    public DbSet<OccupationType> OccupationTypes => Set<OccupationType>();
    public DbSet<DocumentType> DocumentTypes => Set<DocumentType>();
    public DbSet<RelationType> RelationTypes => Set<RelationType>();
    #endregion

    #region Onboarding
    public DbSet<UserRegistration> UserRegistrations => Set<UserRegistration>();
    public DbSet<DirtyPerson> DirtyPersons => Set<DirtyPerson>();
    public DbSet<DirtyPersonContact> DirtyPersonContacts => Set<DirtyPersonContact>();
    public DbSet<DirtyPersonRelative> DirtyPersonRelatives => Set<DirtyPersonRelative>();
    public DbSet<DirtyPersonDocument> DirtyPersonDocuments => Set<DirtyPersonDocument>();
    public DbSet<DirtyPersonOccupation> DirtyPersonOccupations => Set<DirtyPersonOccupation>();
    public DbSet<DirtyInstitution> DirtyInstitutions => Set<DirtyInstitution>();
    public DbSet<DirtyInstitutionContact> DirtyInstitutionContacts => Set<DirtyInstitutionContact>();
    public DbSet<DirtyInstitutionContactPerson> DirtyInstitutionContactPersons => Set<DirtyInstitutionContactPerson>();
    public DbSet<DirtyInstitutionDocument> DirtyInstitutionDocuments => Set<DirtyInstitutionDocument>();
    #endregion


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSnakeCaseNamingConvention();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        builder.Entity<IdentityUserRole<Guid>>().ToTable("user_roles", Schemas.Security)
                .HasKey(m => new
                {
                    m.UserId,
                    m.RoleId
                });
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("user_logins", Schemas.Security)
            .HasKey(
                m => new { m.LoginProvider, m.ProviderKey });
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("user_claims", Schemas.Security)
            .HasKey(m => m.Id);
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("role_claims", Schemas.Security)
            .HasKey(m => m.Id);
        builder.Entity<IdentityUserToken<Guid>>().ToTable("user_tokens", Schemas.Security)
            .HasKey(
                m => new { m.UserId, m.LoginProvider, m.Name });
        builder.Entity<SecApplication>()
            .HasIndex(x => x.Name)
            .IsUnique();

        builder.Entity<User>()
            .HasOne(x => x.Company)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        builder.Entity<UserStatus>()
            .HasOne(x => x.User)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void BeginTransaction()
    {
        if (Database.GetDbConnection().State == ConnectionState.Open)
        {
            return;
        }
        Database.GetDbConnection().Open();
        _transaction = Database.GetDbConnection().BeginTransaction();
    }

    public int Commit()
    {
        var saveChanges = SaveChanges();
        _transaction?.Commit();
        return saveChanges;
    }

    public Task<int> CommitAsync()
    {
        var saveChangesAsync = SaveChangesAsync();
        _transaction?.Commit();
        return saveChangesAsync;
    }

    public IList<TEntity> ExecuteStoredProcedureList<TEntity>(
        string commandText, params object[] parameters) where TEntity : new()
    {
        throw new NotImplementedException();
    }

    public void Rollback()
    {
        _transaction?.Rollback();
    }

    public new DbSet<TEntity> Set<TEntity>() where TEntity : class
    => base.Set<TEntity>();

    public override async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = new CancellationToken())
    {
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.EntryById = _currentUserService.UserId;
                    entry.Entity.EntryDate = DateTime.Now;
                    break;
                case EntityState.Modified:
                    entry.Property(nameof(entry.Entity.EntryById)).IsModified =
                        false;
                    entry.Property(nameof(entry.Entity.EntryDate)).IsModified =
                        false;
                    entry.Entity.UpdatedById = _currentUserService.UserId;
                    entry.Entity.UpdatedDate = DateTime.Now;
                    break;
            }
        }

        var result = await base.SaveChangesAsync(cancellationToken);

        return result;
    }

    public IEnumerable<TElement> SqlQuery<TElement>(string sql,
                                                    params object[] parameters) where
    TElement : class
    => base.Set<TElement>().FromSqlRaw(sql, parameters).AsEnumerable();
}
