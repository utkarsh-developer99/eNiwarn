using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Payment
{
    public class NOCAP_Charge_Verification
    {
        public Guid NOCAP_CVID { get; set; }
        public long ApplicationCode { get; set; }
        public string ApplicationNumber { get; set; }
        public string NOCNumber { get; set; }
        public string ProjectName { get; set; }
        public int PaymentHeadCode { get; set; }
        public string PaymentHeadName { get; set; }
        public decimal TotalCharge { get; set; }
        public decimal TotalPaymentCharge { get; set; }
        public decimal TotalPendingCharge { get; set; }
        public long EO_UserId { get; set; }
        public long Hod_UserId { get; set; }
        public string EO_Name { get; set; }
        public string EO_Mobile { get; set; }
        public string HOD_Name { get; set; }
        public string NocapNOCFilePathName { get; set; }
        public int? ActionId { get; set; }
        public Int64? InvoiceRefId { get; set; }
        public bool isActive { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime EO_CreateDate { get; set; }
        public DateTime? HOD_ApprovedDate { get; set; }
        public List<NOCAP_Charge_Details> NOCAP_Charge_Detailss { get; set; }
        public string Remarks { get; set; }
        public string PullBackRemarks { get; set; }
        public string EO_Remarks { get; set; }
        public string AppTypeDesc { get; set; }
        public string AppPurposeDesc { get; set; }
        public string AppSubTypeName { get; set; }
		[DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
		public DateTime? ActionDate { get; set; }
		public string ActionName { get; set; }

        public NOCAP_Charge_Verification()
        {
            NOCAP_Charge_Detailss = new List<NOCAP_Charge_Details>();
        }
        public bool IsSelfComplinesVerified { get; set; }

        public string DecodeID { get; set; }

       public int PullbackPaymentID { get; set; }
    }
}
