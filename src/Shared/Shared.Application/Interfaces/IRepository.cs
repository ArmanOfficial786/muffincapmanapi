using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Application.Interfaces;
public interface IRepository<T> : IDisposable where T : class
{
    IQueryable<T> SqlQuery(string sql, params object[] parameters);
    // Task<List<T>> SqlQueryAsync(string query, List<SqlParameter> parameters);
    int ExecuteSqlCommand(string sql, bool doNotEnsureTransaction = false, int? timeout = null, params object[] parameters);
    IQueryable<T> All { get; }

    public Task<TResult?> GetFirstOrDefault<TResult>(
        Expression<Func<T, bool>> predicate,
        Func<IQueryable<T>, IOrderedQueryable<T>> orderBy,
        // Func<IQueryable<T>, IIncludableQueryable<T, object>> include,
        Expression<Func<T, TResult>> selector,
        bool disableTracking = true
    );
    public Task<List<TResult>> GetList<TResult>(
    Expression<Func<T, bool>> predicate,
    Func<IQueryable<T>, IOrderedQueryable<T>> orderBy,
    // Func<IQueryable<T>, IIncludableQueryable<T, object>> include,
    Expression<Func<T, TResult>> selector,
    bool disableTracking = true
);
    IQueryable<T> GetAll
        (
        Expression<Func<T, bool>> filter,
        Func<IQueryable<T>, IOrderedQueryable<T>> orderBy,
        params Expression<Func<T, object>>[] includes
        );
    T? GetById(object id);
    Task<T?> GetByIdAsync(object id);
    void Insert(T entity);
    Task<T> InsertAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task<bool> AllAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
    // Task<List<T>> SqlQueryAsync(string query, List<SqlParameter> parameters);
    // Task<string> SqlQueryScalar(string query, List<SqlParameter> parameters);

}
