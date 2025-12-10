using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Utility.ConnectionFactory
{
    public class DapperApplicationContext
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        public DapperApplicationContext(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultDatabase");
        }
        public IDbConnection CreateConnection()
            => new SqlConnection(_connectionString);
    }
}
