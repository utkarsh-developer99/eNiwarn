using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
    public interface IExternalUser
    {
        Task<(List<Users>, int, string)> GetExternalUser(string From, string ToDate);
    }
}
