using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Grievance
{
    public interface IGrievanseResponse
    {
        Task<(List<eNiwarn.Domain.Entities.Grievance.GrievanceResponse>,int,string)> GetListForResponseCode(long ResponseCode);
        Task<(List<eNiwarn.Domain.Entities.Grievance.GrievanceResponse>, int, string)> GetListForGrievanceRefNumber(string GrievanceRefNumber);
        Task<(int, long, string)> Add(Domain.Entities.Grievance.GrievanceResponse obj_Grievance);
        Task<(Domain.Entities.Grievance.GrievanceResponse, int, string)> GetClosedGrievance(string GrievanceRefNumber);
    }
}
