using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Internal.ApplicationLife
{
	public interface IApplicationLife
	{

		Task<(IEnumerable<Domain.Entities.Internal.ApplicationLife.ApplicationLife>, int, string)> Sp_ApplicationLife(int UserId, string? ApplicationCode, DateTime FromDate, DateTime ToDate, string QueryName,int? WorkingDaysCount) ;
	}
}
