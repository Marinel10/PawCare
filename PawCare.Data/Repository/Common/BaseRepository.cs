namespace PawCare.Data.Repository.Common
{
    using Microsoft.EntityFrameworkCore;
    using Contracts.Common;
    public abstract class BaseRepository<TEntity>
       : IRepository<TEntity>
       where TEntity : class
    {

        protected PawCareDbContext dbContext { get; }
        protected DbSet<TEntity> dbSet { get; }


        protected BaseRepository(PawCareDbContext dbContext)
        {
            this.dbContext = dbContext;
            this.dbSet = dbContext.Set<TEntity>();
        }


        public IQueryable<TEntity> All()
        {
            return dbSet.AsQueryable();
        }

        public IQueryable<TEntity> AllAsNoTracking()
        {
            return dbSet.AsNoTracking()
                .AsQueryable();
        }

        public async Task<TEntity?> GetByIdAsync(object id)
        {
            return await dbSet.FindAsync(id);
        }

        public void Add(TEntity entity)
        {
            dbSet.Add(entity);
        }

        public void AddRange(IEnumerable<TEntity> entityCollection)
        {
            dbSet.AddRange(entityCollection);
        }

        public async Task AddAsync(TEntity entity)
        {
            await dbSet.AddAsync(entity);
        }

        public async Task AddRangeAsync(IEnumerable<TEntity> entity)
        {
            await dbSet.AddRangeAsync(entity);
        }

        public void Update(TEntity entity)
        {
            dbSet.Update(entity);
        }


        public void UpdateRange(IEnumerable<TEntity> entityCollection)
        {
            dbSet.UpdateRange(entityCollection);
        }

        public void Remove(TEntity entity)
        {
            dbSet.Remove(entity);
        }

        public void RemoveRange(IEnumerable<TEntity> entityCollection)
        {
            dbSet.RemoveRange(entityCollection);
        }


        public int SaveChanges()
        {
            return  dbContext.SaveChanges();
        }
        public async Task<int> SaveChangesAsync()
        {
            return await dbContext.SaveChangesAsync();
        }

        public void Dispose()
        {
            dbContext.Dispose();
        }
    }
}
