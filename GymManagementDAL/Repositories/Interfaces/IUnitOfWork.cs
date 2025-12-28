using GymManagementDL.Entities;

namespace GymManagementDL.Repositories.Interfaces;

public interface IUnitOfWork
{
    IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new();
    int SaveChange();
}