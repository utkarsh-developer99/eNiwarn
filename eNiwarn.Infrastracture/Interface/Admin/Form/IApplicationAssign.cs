using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
	public interface IApplicationAssign
	{
		public Task<(IEnumerable<ApplicationBasicDetails>, int, string)> GetProjectNamebyUserID(int UserID, int RoleId, string ApplicationMove);
		Task<(int, string)> UpdateTouserID(List<string> applicationCodes, int FromUserID, int ToUserID, int RoleID,string ApplicationMove);

	}
}
