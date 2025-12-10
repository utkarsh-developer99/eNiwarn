using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Grievance
{
    public interface IGrievance
    {


        Task<(List<Domain.Entities.Grievance.Grievance>, int, string)> GetListForMobile(string Mobile, string GrievRefNumber);
        Task<(Domain.Entities.Grievance.Grievance, int, string)> GetGrievanceForGrievRefNumber(string GrievRefNumber, eNiwarn.Domain.Entities.Common.EnumComman.GrievanceStatus enm_GrievanceStatus = eNiwarn.Domain.Entities.Common.EnumComman.GrievanceStatus.NotDefined);

        Task<(List<Domain.Entities.Grievance.Grievance>, int, string)> GetListForToUserID(long? ToUserID=null,int? intGrievanceOfficerID=null, Domain.Entities.Common.EnumComman.GrievanceStatus enu_ = Domain.Entities.Common.EnumComman.GrievanceStatus.NotDefined);

        Task<(int, string, string)> Add(Domain.Entities.Grievance.Grievance obj_Grievance);
        Task<(int, string, string)> Update(Domain.Entities.Grievance.Grievance obj_Grievance, string Query);
        Task<(int, string)> Submit(Domain.Entities.Grievance.Grievance obj_Grievance);
        Task<(int, string, string)> UploadAtt(Domain.Entities.Grievance.Grievance obj_Grievance);
        Task<(int, string)> DeleteAttachmentFile(string GrievanceRefNo);
        Task<(Domain.Entities.Grievance.Grievance, int, string)> GetAttachmentByRef(string strGrievanceRefNumber);
        Task<(int Resolved, int InProcess)> GetGrievanceDashboardAsync(int officerUserId);


    }
}
