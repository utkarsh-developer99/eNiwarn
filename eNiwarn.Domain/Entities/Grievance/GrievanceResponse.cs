using eNiwarn.Domain.Entities.Common;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Grievance
{
    public class GrievanceResponse : CommonDateByOn
    {
        [Required(ErrorMessage = "GrievanceResponseCode Name is required")]
        public string GrievanceResponseCode { get; set; }
        [ScaffoldColumn(false)]
        public string GrievanceRefNumber { get; set; }
        public string InternalFileName { get; set; }
        public IFormFile? ExternalFile { get; set; }
        public string ExternalFileName { get; set; }

        [Required(ErrorMessage = "Grievance Response Details are required")]
        [MinLength(1, ErrorMessage = "Grievance Response cannot be empty")]
        public string GrievanceResponseDetails { get; set; }
        public string EncryptedFilePath { get; set; }
        public  GrievanceResponse()
        {
            EncryptedFilePath = "";
            InternalFileName = "";
            ExternalFileName = "";
            ExternalFile = null;
        }
    }
}
