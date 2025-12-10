using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.PP;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal.EAC
{
    public class EAC_Details : CommonDateByOn
    {
        public long? EAC_ID { get; set; }
        public long AppCode { get; set; }
        public int? ApplicationTypeCode { get; set; }
        public long ApplicationCode { get; set; }
        public int EAC_UserID { get; set; }
        public int EAC_TypeCode { get; set; }
        public bool Forced_EAC { get; set; }
        public int EAC_Count { get; set; }
        public int EAC_OnLine { get; set; }
        public int EAC_OffLine { get; set; }
        public DateTime EAC_Date { get; set; }
        public string EAC_Current_Stage { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int EAC_DecisionCode { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string EAC_Observations { get; set; }
        
        public string EAC_MoM_FilePath { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        //[RegularExpression(@"^\d+$", ErrorMessage = "Please enter only numeric values.")]
        public int RR_DaysToSubmit { get; set; }

        [DataType(DataType.Date)]
        public DateTime? RR_DateSubmitted { get; set; }
        public string RR_DateSubmittedAsString { get {return (RR_DateSubmitted.ToString() == "01/01/0001 00:00:00" ? "" : RR_DateSubmitted?.ToString("dd-MM-yyyy")); } }
        public DateTime? RR_EAC_Date { get; set; }
        public string RR_EAC_DateAsString { get { return (RR_EAC_Date.ToString() == "01/01/0001 00:00:00" ? "" : RR_EAC_Date?.ToString("dd-MM-yyyy")); } }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string RR_EAC_Observations { get; set; }

        public string RR_EAC_MoM_FilePath { get; set; }
        public string EAC_Decision { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public Int32 InternalUser_Id { get; set; }

        public bool EACButtionAction { get; set; }//1 Upsert 0 View
        public string RR_PP_Remarks { get; set; }
        public IFormFile FileName { get; set; }
        public UploadFile uploadFile { get; set; }
        public int StateCode { get; set; }
        public string OldPath { get; set; }
        public string NewFileName { get; set; }
        public string FilePath { get; set; }
        public string Actions { get; set; }
        public string ActionsStage { get; set; }
        public string RR_PP_RevisedReportFilePath { get; set; }
        public string RRStatus { get; set; }
        public string EAC_Final_Remarks { get; set; }
        public DateTime? RR_PP_RevisedReportSubmitDate { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public decimal QuantumKLD { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public decimal QuantumKLY { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public decimal DeWateringQuantumKLD { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public decimal DeWateringQuantumKLY { get; set; }

        //[Required(ErrorMessage = "This field is mandatory to fill.")]
        public decimal SwimmingPoolQuantumKLD { get; set; }

        //[Required(ErrorMessage = "This field is mandatory to fill.")]
        public decimal SwimmingPoolQuantumKLY { get; set; }


        public bool IsQuantumChange { get; set; }
        public decimal Applied_QuantumKLD { get; set; }
        public decimal Applied_QuantumKLY { get; set; }
        public decimal Applied_DeWateringQuantumKLD { get; set; }
        public decimal Applied_DeWateringQuantumKLY { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? QuantumChangeRemarks { get; set; }
        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? QuantumChangeHODRemarks { get; set; }

        public DateTime? RAD_EAC_Date { get; set; }
        public string? RAD_EAC_Observations { get; set; }
        public string? RAD_EAC_MoM_FilePath { get; set; }
        public string? RAD_PP_Remarks { get; set; }
        public string? RAD_PP_RevisedReportFilePath { get; set; }
        public DateTime? RAD_PP_RevisedReportSubmitDate { get; set; }
        public bool? RAD_IsValid { get; set; }
        public int ActionId { get; set; }
        public int EAC_Position { get; set; }
        public DateTime? RAD_IsValidDate { get; set; }
        public string? SpecialConditionforNOC { get; set; }
        public bool? IsEAC_Schedule { get; set; }
        public string? PreviousValue { get; set; }
        public string? ModifiedValue { get; set; }
        public string? EORemarks { get; set; }
        public string? ModifyCategory { get; set; }
        public string? ApprovedBy { get; set; }
        public string? RequestedBy { get; set; }
        public string? HODRemarks { get; set; }

        public EAC_Details()
        {
            uploadFile = new UploadFile();
        }
    }
}
