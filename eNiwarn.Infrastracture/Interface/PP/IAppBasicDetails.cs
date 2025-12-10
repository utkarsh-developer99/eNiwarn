using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.PP
{
    public interface IAppBasicDetails
    {
        public Task<(ApplicationBasicDetails, int, string)> GetAppBasicDetailsDetails(long appCode);

        public Task<(ApplicationBasicDetails, long, string)> UpsertAppBasicDetails(ApplicationBasicDetails entityToUpdate);       
        public Task<(ConstructionCompletionM, int, string)> sp_ConstructionCompletionDetails(ConstructionCompletionM objData,Attachments attachments);
        public Task<(Attachments, int, string)> sp_EvaluationAttachment( Attachments attachments);
        public Task<(Attachments, int, string)> sp_EvaluationOtherCGWAAttachment( Attachments attachments);
        public Task<(int, string)> sp_DeleteConstructionUserIfNotUse(long appCode);
        public Task<(int, string)> sp_ExistingNOCCheckForNOCAPAndSamePortal(string existingNOCNumber);
        public Task<(List<ApplicationBasicDetails>, int, string)> GetApplicationForAdmin(int ApplicationTypeId, string ApplicationNumber, DateTime FromDate, DateTime ToDate);

        public Task<(long, int, string)> UpsertApplicationExemptionGWD(ApplicationBasicDetails entityToUpdate);

        public Task<(ApplicationBasicDetails, int, string)> GetExemptionGroundWaterDetails(long appCode, long userCode);
        public Task<(int, string)> RevivalFeeOff(RevivalWaiveOff objD, string Query);
        public Task<(RevivalWaiveOff, int, string)> GetRevivalWaiveOff(long ApplicationCode);
    }
}
