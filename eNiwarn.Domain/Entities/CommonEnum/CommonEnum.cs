using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.CommonEnum
{
    public class CommonEnum
    {
        public enum enumMeetingTypeCode
        {
            online = 1,
            offline = 2
        }
        public enum enumrebateActionStatus
        {
           
            AssignToHOD = 1,
            ForwardOrReturnToEO = 2,
            ForwardToHOD = 3,
            SiteInspectionAccepted = 4,
            RejectByEO = 5,
            RejectByHOD = 6,
            
        }
        public enum enumAppPurposeCode
        {
            New = 1,
            Renew = 2
        }
        public enum enumApplicationTypeCode
        {
            BulkWaterSupply = 1,
            Industry = 2,
            Infrastructure = 3,
            Mining = 4,
            IndividualDomesticConsumer = 5,
            AgricultureActivities = 6

        }

        public enum enumWFActionStatus
        {
            Received = 0,
            Forward = 1,
            Return = 2,
            Approve = 3,
            Reject = 4,
            RaiseQuery = 5,
            ForwardWithReject = 6,
            RetrunFreshEAC = 7,
            ModifyEAC = 8

        }
        public enum enumStages
        {
            ApplicationReceived = 0,
            Evaluation = 1,
            EAC = 2,
            Recommendation = 3,
            Approval = 4
        }
        public enum enumEACAction
        {
            Schedule = 1,
            Accept = 2,
            Reschedule = 3,
            Reject = 4,
            Approve = 5,
            ApproveWithCondition = 6,
            RevisedReportSubmitted = 7
        }
        public enum enumUserRole
        {
            PP = 0,
            SA = 1,
            ADMN = 2,
            EO = 3,
            NO = 4,
            HOO_RD = 5,
            MEM = 6,
            CHM = 7,
            EAC = 8,
            SiteInspection = 9,
            EOTemp = 10,
            EACTemp = 11,
            HODTemp = 12,
            MEMTemp = 13,
            CHMTemp = 14,
            NodelTemp = 15,
            GO = 16,
            HelpDesk = 17,
            NIC = 18,
            PAO = 19,
            AA = 20
        }

    }
}
