using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class EnumComman
    {
        public int Value { get; set; }
        public string Text { get; set; }
        public enum PaymentMethodMode
        {
            NotDefined = 0,
            OnLine = 1,
            OffLine = 2
        }
        public enum PaymentStatus
        {
            NotDefined = 0,
            SUCCESS = 1,
            FAIL = 2,
            StatusUnknownAbort = 3,
            NoRecordsFound = 4,
            BOOKED = 5,
            PENDING = 6,
            EXPIRED = 7,
            FailedOrRefundIfReceived = 8,
            RefundSettled = 9,
            OFFDSCRD = 10,
            TERMINATE = 11,
            Created = 12,
            Quited = 13,
            Deleted = 14,
            ReInitiation = 15,
            HOLD = 16

        }


        public enum ReceiptStatus
        {
            NotDefined = 0,
            Submitted = 1,
            Incomplete = 2,
            Confirmed = 3,
            PaymentInitiated = 4
        }
        public enum FlagYesNo
        {
            Yes = 1,
            No = 2,
            NotApplicable = 3,
            NotDefined = 4,
        }
        public enum GrievanceStatus
        {
            Submitted = 1,
            Inprocess = 2,
            Closed = 3,
            Escalated = 4,
            NotDefined = 5,
        }

        public enum GrievanceAction
        {
            NotDefined = 0,
            ForwardToConcerningOfficer = 1,
            ForwardToNICTeam = 2,
            ReplyToApplicant = 3,
            Escalated = 4,
            ReplyQuery = 5,
        }
    }
}
