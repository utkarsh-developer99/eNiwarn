using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static eNiwarn.Infrastructure.Utility.Utility;

namespace eNiwarn.Infrastructure.Data.DataAccess.GenericRepository
{
    public abstract class SqlRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {

        //private readonly IConfiguration _configuration;

        //public SqlRepository(IConfiguration configuration)
        //{
        //    _configuration = configuration;
        //    _connectionString = _configuration.GetConnectionString(ConnectionString.CName);
        //    provideName = "System.Data.SqlClient";
        //}

        //private string _connectionString { get; }
        //private string provideName { get; }

        //public IDbConnection Connection
        //{
        //    get { return new SqlConnection(_connectionString); }
        //}

        ////private string _connectionString;
        //private EDbConnectionTypes _dbType;

        ////public SqlRepository(string connectionString)
        ////{
        ////    _dbType = EDbConnectionTypes.SQL;
        ////    _connectionString = connectionString;
        ////}

        //public IDbConnection GetOpenConnection()
        //{
        //    return DbConnectionFactory.GetDbConnection(_dbType, _connectionString);
        //}

        public abstract void DeleteAsync(long id);
        public abstract Task<IEnumerable<TEntity>> GetAllAsync();
        public abstract Task<TEntity> FindAsync(long id);
        public abstract void InsertAsync(TEntity entity);
        public abstract void UpdateAsync(TEntity entityToUpdate);
    }
}
