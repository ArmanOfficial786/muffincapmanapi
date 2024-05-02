using System.Linq.Expressions;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Shared.Application.Interfaces;

namespace Shared.Infrastructure.Repositories;
public class GenericRepository<T> : IRepository<T> where T : class
{
    private DbContext context;
    internal DbSet<T> dbSet;
    private bool _disposed;
    private readonly IConfigurationProvider _mapperConfig;

    public GenericRepository(DbContext context, IConfigurationProvider mapperConfig)
    {

        this.context = context;
        dbSet = context.Set<T>();
        _mapperConfig = mapperConfig;
    }

    public IQueryable<T> All => dbSet.AsQueryable();
    public async Task<bool> AllAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default
    )
        => await dbSet.AllAsync(predicate, cancellationToken);


    public void Delete(T entity) => context.Remove(entity);

    //public void DeleteAsync(T entity) => context.Remo

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    public virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
            context.Dispose();
        _disposed = true;
    }

    public async Task<int> ExecuteSqlCommandAsync(string sql, bool doNotEnsureTransaction = false, int? timeout = null, params object[] parameters)
    {
        await Task.Delay(0);
        throw new NotImplementedException();
    }

    /// <summary>
    /// Gets the first or default entity based on a predicate, orderby delegate and include delegate. This method default no-tracking query.
    /// </summary>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <param name="disableTracking"><c>True</c> to disable changing tracking; otherwise, <c>false</c>. Default to <c>true</c>.</param>
    /// <param name="cancellationToken">Cancellation Token to cancel the task</param>
    /// <returns>An <see cref="IPagedList{T}"/> that contains elements that satisfy the condition specified by <paramref name="predicate"/>.</returns>
    /// <remarks>This method default no-tracking query.</remarks>
    public async Task<TResult?> GetSingleOrDefaultAsync<TResult>(
        Expression<Func<T, bool>> predicate,
        bool disableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<T> query = dbSet;
        if (disableTracking)
        {
            query = query.AsNoTracking();
        }

        if (predicate != null)
        {
            query = query.Where(predicate);
        }

        return await query.ProjectTo<TResult>(_mapperConfig).FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>
    /// Gets the first or default entity based on a predicate, orderby delegate and include delegate. This method default no-tracking query.
    /// </summary>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <param name="disableTracking"><c>True</c> to disable changing tracking; otherwise, <c>false</c>. Default to <c>true</c>.</param>
    /// <param name="cancellationToken">Cancellation Token to cancel the task</param>
    /// <returns>An <see cref="IPagedList{T}"/> that contains elements that satisfy the condition specified by <paramref name="predicate"/>.</returns>
    /// <remarks>This method defaults to no-tracking query.</remarks>
    public async Task<T?> GetSingleOrDefaultAsync(
        Expression<Func<T, bool>> predicate,
        bool disableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<T> query = dbSet;
        if (disableTracking)
        {
            query = query.AsNoTracking();
        }

        if (predicate != null)
        {
            query = query.Where(predicate);
        }

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>
    /// Gets the first or default entity based on a predicate, orderby delegate and include delegate. This method default no-tracking query.
    /// </summary>
    /// <param name="selector">The selector for projection.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <param name="orderBy">A function to order elements.</param>
    /// <param name="disableTracking"><c>True</c> to disable changing tracking; otherwise, <c>false</c>. Default to <c>true</c>.</param>
    /// <returns>An <see cref="IPagedList{T}"/> that contains elements that satisfy the condition specified by <paramref name="predicate"/>.</returns>
    /// <remarks>This method default no-tracking query.</remarks>
    public async Task<List<TResult>> GetListAsync<TResult>(
        Expression<Func<T, bool>> predicate,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool disableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<T> query = dbSet;
        if (disableTracking)
        {
            query = query.AsNoTracking();
        }

        if (predicate != null)
        {
            query = query.Where(predicate);
        }

        if (orderBy != null)
        {
            return await orderBy(query).ProjectTo<TResult>(_mapperConfig).ToListAsync(cancellationToken);
        }
        else
        {
            return await query.ProjectTo<TResult>(_mapperConfig).ToListAsync(cancellationToken);
        }
    }

    public async Task<List<T>> GetListAsync(
        Expression<Func<T, bool>> predicate,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool disableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<T> query = dbSet;
        if (disableTracking)
        {
            query = query.AsNoTracking();
        }

        if (predicate != null)
        {
            query = query.Where(predicate);
        }

        if (orderBy != null)
        {
            return await orderBy(query).ToListAsync(cancellationToken);
        }
        else
        {
            return await query.ToListAsync(cancellationToken);
        }
    }

    public IQueryable<T> GetAll(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        params Expression<Func<T, object>>[] includes
    )
    {
        IQueryable<T> query = dbSet;

        if (filter != null)
            query = query.Where(filter);

        if (orderBy != null)
            query = orderBy(query);

        if (includes != null)
            foreach (var include in includes)
                query = query.Include(include);

        return query;
    }

    public T? GetById(object id) => dbSet.Find(id);

    public async Task<T?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        => await dbSet.FindAsync(id, cancellationToken);

    public void Insert(T entity) => dbSet.Add(entity);

    public async Task<T> InsertAsync(T entity)
    {
        await dbSet.AddAsync(entity);
        return entity;
    }

    public IQueryable<T> SqlQuery(string sql, params object[] parameters) => dbSet.FromSqlRaw(sql, parameters);

    public void Update(T entity) => dbSet.Update(entity);

    /*
    public async Task<List<T>> SqlQueryAsync(string query, List<SqlParameter> parameters)
    {
        List<T> list = new List<T>();
        T obj = default(T);
        using (var command = context.Database.GetDbConnection().CreateCommand())
        {
            command.CommandText = query;
            command.CommandType = CommandType.StoredProcedure;

            if (parameters?.Count() > 0)
            {
                for (int i = 0; i < parameters.Count(); i++)
                {
                    command.Parameters.Add(parameters[i]);
                }
            }
            await context.Database.OpenConnectionAsync();
            using (var dr = await command.ExecuteReaderAsync())
            {
                while (dr.Read())
                {
                    obj = Activator.CreateInstance<T>();
                    foreach (PropertyInfo prop in obj.GetType().GetProperties())
                    {
                        if (!object.Equals(dr[prop.Name], DBNull.Value))
                            prop.SetValue(obj, dr[prop.Name], null);
                    }
                    list.Add(obj);
                }
                return list;
            }
        }
    }

    public async Task<string> SqlQueryScalar(string query, List<SqlParameter> parameters)
    {
        string obj = default(string);
        using (var command = context.Database.GetDbConnection().CreateCommand())
        {
            command.CommandText = query;
            command.CommandType = CommandType.StoredProcedure;

            if (parameters?.Count() > 0)
            {
                for (int i = 0; i < parameters.Count(); i++)
                {
                    command.Parameters.Add(parameters[i]);
                }
            }
            await context.Database.OpenConnectionAsync();
            var res = await command.ExecuteScalarAsync();
            return (string)res;
        }
    }
    */
}
