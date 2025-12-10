using eNiwarn.Domain.Entities.Common;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP.SelfCompliance
{
    public class WorkFlowMeterDetails : CommonDateByOn
    {
        public Guid WFMID { get; set; }
        public Guid SelfComplianceID { get; set; }
        public long AppCode { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string MeterID { get; set; }
        public string WellPurpose { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string DrillingAgencyDetails { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public int LiftingDeviceCode { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public int AquiferTypeCode { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public int PrincipalAquiferCode { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public int MajorAquiferCode { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public int TypeOfAbstStructCode { get; set; }
        public string TypeOfAbstStructDesc { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string DataLoggerID { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Required(ErrorMessage = "Please select a date.")]
        public DateTime WFMInstallationDate { get; set; }
        public string? Remarks { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public bool IsDeleted { get; set; }
        public string? Mode { get; set; }
        public int? WFMInstalledNos { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public IFormFile GeoTaggedPhoto { get; set; }
        public string GeoTaggedPhotoPath { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public IFormFile DataFilePdf { get; set; }

        public string? DataFilePdfPath { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public IFormFile DataFileExcel { get; set; }

        public string? DataFileExcelPath { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public int? StateCode { get; set; }
        //public bool IsCompliance { get; set; }
        //public bool? IsInspection { get; set; }
        public Guid? SelfInspectionID { get; set; }
        public DateTime? InspectionDate { get; set; }
        public int? InspectionBy { get; set; }
        public bool IsFinalSubmit { get; set; }
        public string LiftingDeviceDesc { get; set; }
        public string AquiferType { get; set; }
        public string PrincipalAquifer { get; set; }
        public string MajorAquifer { get; set; }
        public Guid RaiseQuerySelfInspectionId { get; set; }

        [Required(ErrorMessage = "Please enter Raise Query Respone.")]
        public string? RaiseQueryResponse { get; set; }

    }
}
