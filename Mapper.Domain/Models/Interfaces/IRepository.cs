
namespace Mapper.Domain.Models.Interfaces
{
    public interface IRepository<T> where T : class
    {
        public Task CreateAsync(T entity);
        public Task<T?> GetByIdAsync(int id);
        public Task<List<T>> GetAllAsync();
        public Task UpdateAsync(T entity);
        public Task DeleteAsync(int id);

        public Task<bool> ExistAsync(int id);

        public Task<T?> FindBySerialCodeAsync(Guid id);

        public Task<T?> FindByInternalCodeAsync(string code);
    }
}
