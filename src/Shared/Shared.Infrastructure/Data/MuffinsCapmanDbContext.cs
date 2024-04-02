using System.Data;
using System.Data.Common;
using Common.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Security.Domain.Entities;
using Shared.Application.Interfaces;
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

    public DbSet<SecApplication> Applications { get; set; }
    public DbSet<AppModulePermission> Functions { get; set; }
    public DbSet<AppModule> Modules { get; set; }
    public DbSet<RoleAppModulePermission> RoleModuleFunctions { get; set; }
    public DbSet<UserAppModulePermission> UserModuleFunctions { get; set; }

    public override DbSet<Role> Roles { get; set; }
    public override DbSet<User> Users { get; set; }
    public DbSet<UserStatus> UserStatuses { get; set; }
    public DbSet<LoginLog> LoginLogs { get; set; }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        _ = builder.Entity<User>().ToTable("users").HasKey(m => m.Id);
        _ = builder.Entity<Role>().ToTable("roles").HasKey(m => m.Id);
        _ = builder.Entity<IdentityUserRole<Guid> >().ToTable("user_roles")
                .HasKey(m => new
        {
            m.UserId,
            m.RoleId
        });
        _ =
            builder.Entity<IdentityUserLogin<Guid> >().ToTable("user_logins").
                HasKey(
                m => new { m.LoginProvider, m.ProviderKey });
        _ =
            builder.Entity<IdentityUserClaim<Guid> >().ToTable("user_claims").
                HasKey(
                m => m.Id);
        _ =
            builder.Entity<IdentityRoleClaim<Guid> >().ToTable("role_claims").
                HasKey(
                m => m.Id);
        _ =
            builder.Entity<IdentityUserToken<Guid> >().ToTable("user_tokens").
                HasKey(
                m => new { m.UserId, m.LoginProvider, m.Name });

        _ = builder.Entity<SecApplication>()
                .HasIndex(x => x.Name)
                .IsUnique();

        _ = builder.Entity<AppModule>()
                .HasOne(x => x.Application)
                .WithMany(x => x.Modules)
                .HasForeignKey(x => x.ApplicationId)
                .OnDelete(DeleteBehavior.Restrict);

        _ = builder.Entity<User>()
                .HasOne(x => x.Company)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

        _ = builder.Entity<UserStatus>()
                .HasOne(x => x.User)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

        _ = builder.Entity<AppModule>()
                .HasIndex(x => new { x.ApplicationId, x.Name })
                .IsUnique();

        _ = builder.Entity<AppModule>().HasMany(x => x.Roles).WithMany(
            y => y.Modules).UsingEntity(join => join.ToTable("RoleModule"));

        _ = builder.Entity<RoleAppModulePermission>()
                .HasKey(sc => new
        {
            sc.RoleId,
            sc.ModuleFunctionId
        });

        _ = builder.Entity<UserAppModulePermission>()
                .HasKey(sc => new
        {
            sc.User,
            sc.ModulePermission
        });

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
