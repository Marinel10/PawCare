namespace PawCare.Data.Repository.Contracts.Common
{
    using Models.Contracts;

    public interface ISoftDeleteableRepository<TEntity>: IRepository<TEntity>
       where TEntity : class, ISoftDeleteableEntity
    {
        IQueryable<TEntity> AllWithDeleted();

        IQueryable<TEntity> AllWithDeletedAsNoTracking();

        void SoftDelete(TEntity entity);

        void Recover(TEntity entity);
    }
}
