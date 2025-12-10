using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP.SelfCompliance
{
    public class SelfCompPZDetails
    {
        public int Row_No { get; set; }
        public Guid PZDetailID { get; set; }
        public Guid SelfCompliancePart2ID { get; set; }
        public long AppCode { get; set; }
        public int MonitoringStructureTypeID { get; set; }
        public string MonitoringStructureTypeName { get; set; }
        public IFormFile PhotoPathFile { get; set; }
        public string PhotoPath { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string StationCode { get; set; }
        public string VendorName { get; set; }
        public string DataloggerID { get; set; }
        public string Remarks { get; set; }
        public string DwlrIsInstalled_String { get; set; }
        public bool DwlrIsInstalled { get; set; }
       
        public string? DataAttachmentPath { get; set; }
        public IFormFile? DataAttachmentFile { get; set; }
        public string? InspectionRemarks { get; set; }
        public Guid? SelfInspectionID { get; set; }
        public int? InspectionBy { get; set; }
        public DateTime? InspectionDate { get;set; }
    }
}
