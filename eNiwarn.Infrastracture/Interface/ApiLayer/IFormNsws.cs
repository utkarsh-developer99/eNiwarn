using eNiwarn.Domain.Entities.ApiLayer;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Interface.ApiLayer
{
    public interface IFormNsws
    {
        public Task<NSWSUser> InsertData(NSWSUser ObjNSWSUser);
        public Task<int> InsertDataLog(string EntryPoint, string StatusCode, string Error);
    }
}
