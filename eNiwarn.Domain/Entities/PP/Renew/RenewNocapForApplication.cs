using eNiwarn.Domain.Entities.Common;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP.Renew
{
    public class RenewNocapForApplication
    {
        public long ApplicationCode { get; set; }
        public string? ApplicationNumber { get; set; }
        public int NocapStateCode { get; set; }
        public string? NOCNumber { get; set; }

        public int NocapNOCFilePathID { get; set; }
        public string? NocapNOCFilePathName { get; set; }
        public IFormFile? NocapNOCFilePath { get; set; }
        public string? FullNocapNOCFilePath { get; set; }

        public int SelfComplianceFilePathID { get; set; }
        public string? SelfComplianceFilePathName { get; set; }
        public IFormFile? SelfComplianceFilePath { get; set; }
        public string? FullSelfComplianceFilePath { get; set; }


        public string? SelfComplianceSubmitted { get; set; }
        public string? Rebate { get; set; }
        public DateTime? RebateFromDate { get; set; }
        public DateTime? RebateToDate { get; set; }
        public UploadFile uploadNOCFile { get; set; }
        public UploadFile uploadSelfComplianceFile { get; set; }

        public decimal TotalKLD_Abstraction { get; set; }
        public decimal TotalKLY_Abstraction { get; set; }
        public decimal TotalKLD_Dewatering { get; set; }
        public decimal TotalKLY_Dewatering { get; set; }
        public int TotalStructure { get; set; }
        public int TotalNumberOfPZ { get; set; }
        public int TotalNumberOfDWLR { get; set; }
        public string IsWhetherEligibleForRebate { get; set; }
        public string IsRebateByEOVerifiedNextRenewal { get; set; }
        public int Geology_EO { get; set; }
        public string GeologyName { get; set; }
        public bool PenaltiesWaveOffRequest { get; set; }
        public string ReasonForPenaltiesWaveOffRequest { get; set; }
        public bool? PenaltiesWaveOffRequest_EO { get; set; }
        public string? ReasonForPenaltiesWaveOffRequest_EO { get; set; }
        public string? PenaltiesWaveOffRequestFilePathName { get; set; }
        public IFormFile? PenaltiesWaveOffRequestFilePath { get; set; }
        public long? PenaltiesWaveOffRequestFilePathID { get; set; }
        public string? FullPenaltiesWaveOffRequestFilePath { get; set; }
        public string? IsSelfComplinesVerified { get; set; }
        public bool? IsDoubleTaxationApplicable { get; set; }
        public bool? IsDoubleTaxationApplicableVerify { get; set; }



        public RenewNocapForApplication()
        {
            uploadNOCFile = new UploadFile();
            uploadSelfComplianceFile = new UploadFile();
        }

    }
    public class NocapAllData
    {

        public long NOC_NOCAP_Id { get; set; }
        public long ApplicationCode { get; set; }
        public long FirstAppCode { get; set; }
        public string? NOCNumber { get; set; }
        public int IsExemption { get; set; }
        public DateTime NOCDateOfIssuance { get; set; }
        public string? ApplicationNumber { get; set; }
        public string? ProjectName { get; set; }
        public string? Email { get; set; }
        public string? UserEmailID { get; set; }
        public string? Mobile { get; set; }
        public string? UserMobileNo { get; set; }
        public string? Address { get; set; }
        public int StateCode { get; set; }
        public string? StateName { get; set; }
        public int DistrictCode { get; set; }
        public string? DistrictName { get; set; }

        public int SubDistrictCode { get; set; }

        public int Pincode { get; set; }
        public string? PostalAddress { get; set; }

        public int CommStateCode { get; set; }
        public string? CommStateName { get; set; }
        public int CommDistrictCode { get; set; }
        public string? CommDistrictName { get; set; }

        public int CommSubDistrictCode { get; set; }
        public string? CommSubDistrictName { get; set; }
        public int CommPincode { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }

        public int ApplicationPurposeCode { get; set; }
        public string? AppPurposeDesc { get; set; }
        public int ApplicationTypeCode { get; set; }
        public string? AppTypeDesc { get; set; }

        public int ApplicationTypeCatCode { get; set; }
        public string? AppTypeCatDesc { get; set; }
        public int WaterQualityCode { get; set; }
        public string? WaterQualityDesc { get; set; }

        public DateTime NOC_ValidUpto { get; set; }
        public DateTime SubmittedDate_NOCValidFrom { get; set; }

        public int RegionalOfficeCode { get; set; }
        public string? RegionalOfficeAddress { get; set; }
        public char RelaxationScheme { get; set; }
        public char MSME { get; set; }
        public int GeologyCode { get; set; }
        public string? GeologyDesc { get; set; }

        public int AreaTypeCatCode { get; set; }
        public string? AreaTypeCatDesc { get; set; }

        public int NoOfExistingGWAbstractionStructures { get; set; }
        public int NoOfProposedGWAbstractionStructures { get; set; }
        public int Existing_BWCount { get; set; }
        public int Existing_TWCount { get; set; }
        public int Existing_DWCount { get; set; }
        public int Existing_DCBCount { get; set; }
        public int Existing_MPCount { get; set; }
        public int Existing_MPuCount { get; set; }
        public int Proposed_BWCount { get; set; }
        public int Proposed_TWCount { get; set; }
        public int Proposed_DWCount { get; set; }
        public int Proposed_DCBCount { get; set; }
        public int Proposed_MPCount { get; set; }
        public int Proposed_MPuCount { get; set; }
        public int GWREYears { get; set; }

        public decimal QuantumKLD_abstraction { get; set; }
        public decimal QuantumKLY_abstraction { get; set; }
        public decimal QuantumKLD_dewatering { get; set; }
        public decimal QuantumKLY_dewatering { get; set; }

        public int NoOfMinePitsExisting { get; set; }
        public int NoOfMinePitsProposed { get; set; }
        public int IssuedLetterTypeCode { get; set; }
        public string? IssuedLetterTypeName { get; set; }

        public DateTime CreatedOnByExUC { get; set; }
        public DateTime SubmittedOnByExUC { get; set; }

        public string? SubDistrictName { get; set; }

        public int NumberOfPZ { get; set; }
        public int NumberOfDWLR { get; set; }
        public int IsExpansion { get; set; }

        public decimal TotalKLD_Abstraction { get; set; }
        public decimal TotalKLY_Abstraction { get; set; }
        public decimal TotalKLD_Dewatering { get; set; }
        public decimal TotalKLY_Dewatering { get; set; }
        public int TotalStructure { get; set; }
        public int TotalNumberOfPZ { get; set; }
        public int TotalNumberOfDWLR { get; set; }

        public decimal FinalTotalKLD_Abstraction { get; set; }
        public decimal FinalTotalKLY_Abstraction { get; set; }
        public decimal FinalTotalKLD_Dewatering { get; set; }
        public decimal FinalTotalKLY_Dewatering { get; set; }
        public int FinalTotalStructure { get; set; }
        public int FinalTotalNumberOfPZ { get; set; }
        public int FinalTotalNumberOfDWLR { get; set; }


        public bool IsNocapQuantumVerified { get; set; }

        public string? OrigNOCNumber { get; set; }
        public int OrigNOCStartDateIsBit { get; set; }
        public DateTime OrigNOCStartDate { get; set; }
        public string? ActionName { get; set; }
        public bool? IsDoubleTaxationApplicable { get; set; } 
        public char? IsSelfComplianceSubmitted { get; set; } 
    }
}
