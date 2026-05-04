using System.Linq.Expressions;

namespace ElectronicLibrary.Repositories
{
    public interface IRepository<T> where T : class
    {
        T? GetById(int id);
        IEnumerable<T> GetAll();
        void Add(T entity);
        void Delete(T entity);

        IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
        bool Exists(int id);
        int Count();
    }
}