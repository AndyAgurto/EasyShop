namespace Shared
{
    /// <summary>
    /// Interfaz genérica para el patrón Repository.
    /// </summary>
    /// <typeparam name="T">Tipo de entidad.</typeparam>
    public interface IRepository<T>
    {
        IEnumerable<T> GetAll();
        T? GetById(int id);
        void Add(T entity);
        bool Update(T entity);
        bool Delete(int id);
    }
}