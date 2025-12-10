using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.GenericRepository
{
    public interface IGenericRepository<TEntity>
    {
        //IDbConnection GetOpenConnection();
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<TEntity> FindAsync(long id);
        void InsertAsync(TEntity entity);
        void DeleteAsync(long id);
        void UpdateAsync(TEntity entityToUpdate);        
    }
}
