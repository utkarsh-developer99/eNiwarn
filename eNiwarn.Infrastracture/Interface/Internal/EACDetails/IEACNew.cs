using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.EAC;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace eNiwarn.Infrastructure.Interface.Internal.EACDetails
{
    public interface IEACNew
    {

        public Task<IEnumerable<ApplicationBasicDetails>> sp_IN_EAC_ListForm(Int64 ApplicationCode, Int32 UserId, Int32 RoleId, Int32 ActionId, string Query, DateTime? EAC_Date, Int32? EAC_TypeCode);
        public Task<ApplicationBasicDetails> sp_IN_EAC_ListFormDetail(Int64 ApplicationCode, Int32 UserId, Int32 RoleId, Int32 ActionId, string Query);
        public Task<ApplicationBasicDetails> SP_IN_EAC_Schedule(ApplicationBasicDetails applicationBasicDetails);
        public Task<ApplicationBasicDetails> SP_IN_EAC_Decision(ApplicationBasicDetails applicationBasicDetails);
        public Task<IEnumerable<EAC_Schedule>> EACDateChange(long ApplicationCode);
        public Task<IEnumerable<EAC_Schedule>> I_sp_EACTimeSlot();
        public Task<IEnumerable<ApplicationBasicDetails>> sp_IN_EACSummary(long ApplicationCode);

        public Task<(IEnumerable<MailBodyContent>, int, string)> sp_IN_MailBodyContent(string MailType);
        public Task<(EAC_Movement_Histry, int, string)> SP_IN_Get_Count_Application_EACHistory(Int32 UserId, Int32 RoleId, string Query);
        public Task<ApplicationBasicDetails> sp_IN_EAC_ListForm1(Int64 ApplicationCode, Int32 UserId, Int32 RoleId, Int32 ActionId, string Query);
        public Task<(int, string)> SP_IN_UPSERT_APC(Int64 ApplicationCode, bool isActive, string RR_PP_Remarks, Int32 UserId, string Query);
        public Task<(int, string)> SP_IN_UPSERT_RAD(Int64 ApplicationCode, bool isActive, string RR_PP_Remarks, Int32 UserId, string Query,int ActionId);
        public Task<(UploadFile, int, string)> sp_RevisedReportAttachment(UploadFile eac_Details, string Query);
        public Task<(List<EAC_Schedule>, int, string)> SP_IN_GetTimeSlotByOfficeId(Int32 UserId, DateTime SelectedDate, long ApplicationCode, Int32 RoleId, string Query, string Session);
        public Task<(int, string)> SP_IN_BulkEAC_Schedule(List<ECABulkSchedule> eCABulkSchedule, Int32 CreatedBy, string Query, bool isActive, Int32 EAC_ActionID, bool isAccepted,string EmailBCC);

        public Task<(Attachments, int, string)> sp_FileUploadAttachment(Attachments attachments);
        public Task<(IEnumerable<Users_Internal>, int, string)> SP_IN_GetUserAssignDetailFrom_EAC(long ApplicationCode, string Query, int InternalActionStatus, int Geology);

        public Task<(ApplicationBasicDetails, int, string)> SP_IN_EACSummary_ForDashBoard(long ApplicationCode, int UserId, int RoleId);
        public Task<(int, string)> SP_IN_EAC_ConditionRemarks(long applicationCode, long createby, List<EAC_Condition_Remarks> eAC_Condition_s);

        public Task<IEnumerable<ApplicationBasicDetails>> sp_IN_EAC_ModificationListForm(Int64 ApplicationCode, Int32 ActionId, string Query, DateTime? EAC_Date, Int32? EAC_TypeCode);

        public Task<(EAC_Details, int, string)> sp_IN_EAC_ModificationDetailsForm(Int64 ApplicationCode, string Query); 
        public Task<(EAC_Details, int, string)> sp_IN_EAC_Details_Update(EAC_Details model, string Query);
        
        public Task<IEnumerable<ApplicationBasicDetails>> sp_IN_POST_EAC_Form(string Query);
        
        public Task<(ApplicationBasicDetails, int, string)> sp_IN_Modify_EAC_Update(ApplicationBasicDetails model, string Query);
         Task<(List<ApplicationBasicDetails>, int, string)> sp_IN_EAC_ScheduleDetail(long applicationCode, int userId, int roleId, int actionId, string query);
     
       public Task<ApplicationBasicDetails> SP_IN_EAC_Cancel(ApplicationBasicDetails entity); 
       public Task<IEnumerable<ApplicationBasicDetails>> sp_IN_Modify_EAC_Form(int UserId, Int64 ApplicationCode, string Query);
        public Task<(ApplicationBasicDetails, int, string)> sp_IN_Modify_EAC_DetailsForm(Int64 ApplicationCode, string Query);
        public Task<IEnumerable<ApplicationBasicDetails>> sp_IN_EAC_Modification_ListForm(Int64 ApplicationCode, int UserId, string Query);
        public Task<(ApplicationBasicDetails, int, string)> sp_IN_EAC_Modification_DetailsForm(Int64 ApplicationCode, int UserId, string Query);
        public Task<(ApplicationBasicDetails, int, string)> sp_IN_EAC_Modification_Update(ApplicationBasicDetails model, string Query);
        public Task<IEnumerable<ApplicationBasicDetails>> sp_IN_EAC_Count_Form(Int64 ApplicationCode, int UserId, string Query);
        public Task<(ApplicationBasicDetails, int, string)> sp_IN_EAC_Count_DetailsForm(Int64 ApplicationCode, string Query);
        public Task<(ApplicationBasicDetails, int, string)> sp_IN_Modify_EAC_Count_Update(ApplicationBasicDetails model, string Query);

    }
}
