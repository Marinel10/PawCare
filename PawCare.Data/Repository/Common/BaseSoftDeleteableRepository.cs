namespace PawCare.Data.Repository.Common
{
    using Microsoft.EntityFrameworkCore;
    using Models.Contracts;
    using Contracts.Common;
    public abstract class BaseSoftDeleteableRepository<TEntity> : BaseRepository<TEntity>,
      ISoftDeleteableRepository<TEntity>
       where TEntity : class, ISoftDeleteableEntity
    {
        protected BaseSoftDeleteableRepository(PawCareDbContext dbContext)
            : base(dbContext)
        {

        }

        public IQueryable<TEntity> AllWithDeleted()
        {
            return this.dbSet
                .IgnoreQueryFilters()
                .AsQueryable();
        }

        public IQueryable<TEntity> AllWithDeletedAsNoTracking()
        {
            return this.dbSet
                .IgnoreQueryFilters()
                .AsNoTracking();
        }

        public void SoftDelete(TEntity entity)
        {
            entity.IsDeleted = true;
        }

        public void Recover(TEntity entity)
        {
            entity.IsDeleted = false;
        }
    }
}
