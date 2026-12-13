namespace PawCare.Data.Repository.Contracts.Common
{
    public interface IRepository<TEntity>
       where TEntity : class
    {
        IQueryable<TEntity> All();

        IQueryable<TEntity> AllAsNoTracking();

        Task<TEntity?> GetByIdAsync(object id);

        void Add(TEntity entity);

        Task AddAsync(TEntity entity);

        Task AddRangeAsync(IEnumerable<TEntity> entity);

        void Update(TEntity entity);

        void UpdateRange(IEnumerable<TEntity> entityCollection);

        void Remove(TEntity entity);

        void RemoveRange(IEnumerable<TEntity> entityCollection);

        int SaveChanges();

        Task<int> SaveChangesAsync();

        void Dispose();
    }
}
