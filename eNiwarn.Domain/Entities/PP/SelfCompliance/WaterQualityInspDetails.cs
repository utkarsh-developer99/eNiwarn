using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP.SelfCompliance
{
    public class WaterQualityInspDetails
    {
        public long WaterQualityDtailsId { get; set; }
        public long WaterQualityInspId {  get; set; }
        public long SelfComplianceId { get; set; }
        public long AppCode {  get; set; }
        public string SampleSource { get; set; }
        public DateTime DateOfSmpling { get; set; }
        public string GeotaggedPhotoPath { get; set; }
        public IFormFile GeotaggedPhoto { get; set; }
        public string DataFile { get; set; }
        public IFormFile DataFilePath { get; set; }
        public string Remarks { get; set; }
    }
}
