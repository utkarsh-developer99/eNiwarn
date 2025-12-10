using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal
{
    public class OrgDashBoardAllData : CommonDateByOn
    {
        public int RowNo { get; set; }
        public long ApplicationCode { get; set; }
        public string? ApplicationNumber { get; set; }
        public string? CompanyName { get; set; }
        public string? ProjectName { get; set; }
        public string? AppTypeDesc { get; set; }
        public int ApplicationTypeCode { get; set; }
        public int ApplicationPurposeCode { get; set; }
        public string? ActionName { get; set; }
        public string? InternalFromUserName { get; set; }
        public string? InternalToUserName { get; set; }
        public int InternalFromUserID { get; set; }
        public int InternalToUserID { get; set; }
        public decimal QuantumKLD { get; set; }
        public string? AreaTypeCatDesc { get; set; }
        public string? StageName { get; set; }
        public string? AppPurposeDesc { get; set; }
        public DateTime SubmittedDate { get; set; }
        public DateTime ReceiptDate { get; set; }
        public DateTime ActionDate { get; set; }
        public int ApplicationStatus { get; set; }
        public string? NocFilePath { get; set; }
        public string? SelfComplianceNOCAPFolderPath { get; set; }
        public string? NOCAP_NOC_Path { get; set; }
        public string? NOCNumber { get; set; }
        public string? RefNOCNumber { get; set; }
        public string? OLD_QuantuamKLD { get; set; }
        public string? SortOfficeName { get; set; }
        public bool? IsPaymentStatus { get; set; }
        public int CurrentStageId { get; set; }
        public int CurrentActionId { get; set; }
        public string CurrentStage { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime CurrentStatusDate { get; set; }
        public string CurrentUserName { get; set; }
        public int? WorkingDaysCount { get;set; }
        public string DistrictName { get; set; }
        public string BlockName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public decimal QuantumKLY { get; set; }

    }
}
