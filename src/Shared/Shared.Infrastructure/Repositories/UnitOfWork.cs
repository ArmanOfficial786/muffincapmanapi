using System.Collections;
using AutoMapper;
using Shared.Application.Interfaces;

namespace Shared.Infrastructure.Repositories;
public class UnitOfWork : IUnitOfWork
{
    private IDbContext _context;
    private bool _disposed;
    private Hashtable _repositories = new Hashtable();
    private readonly IConfigurationProvider _mapperConfig;
    public UnitOfWork(IDbContext context, IMapper mapper)
    {
        _context = context;
        _mapperConfig = mapper.ConfigurationProvider;
    }

    public void BeginTransaction()
    {
        _context.BeginTransaction();
    }

    public int Commit()
    {
        return _context.Commit();
    }

    public Task<int> CommitAsync()
    {
        return _context.CommitAsync();
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    public virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _context.Dispose();

            if (_repositories != null && _repositories.Values != null && _repositories.Values.OfType<IDisposable>().Any())
            {
                foreach (IDisposable repository in _repositories.Values)
                {
                    repository.Dispose();
                }
            }
        }
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    public IRepository<TEntity> Repository<TEntity>() where TEntity : class
    {
        var type = typeof(TEntity).Name;
        var repo = _repositories[type];
        if (_repositories.ContainsKey(type) && repo != null)
            return (IRepository<TEntity>)repo;
        else
        {
            var repositoryType = typeof(GenericRepository<>);
            _repositories.Add(type, Activator.CreateInstance(repositoryType.MakeGenericType(typeof(TEntity)), _context, _mapperConfig));
            repo = _repositories[type];
            if (repo != null)
                return (IRepository<TEntity>)repo;
            else
                throw new Exception("Repository could not be added");
        }
    }

    public void Rollback()
    {
        _context.Rollback();
    }

    public int SaveChanges()
    {
        return _context.SaveChanges();
    }

    public Task<int> SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
