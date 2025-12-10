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
    public class Grievance : CommonDateByOn
    {

        [ScaffoldColumn(false)]
        public string GrievanceRefNumber { get; set; }

        [Required(ErrorMessage = "Applicant Name is required")]
        [MinLength(1, ErrorMessage = "Applicant Name cannot be empty")]
        public string ApplicantName { get; set; }
        [Required(ErrorMessage = "Application Number is required.")]
        public long? ApplicationCode { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [MinLength(10, ErrorMessage = "Email Name cannot be empty")]
        public string Email { get; set; }



        [Required(ErrorMessage = "Mobile is required")]
        //[RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Invalid mobile number")]
        
        public string Mobile { get; set; }

      
        [MinLength(1, ErrorMessage = "Address cannot be empty")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Grievance Cat is required")]
        public int GrievanceCatCode { get; set; }
        public int GrievanceSubCatCode { get; set; }
        public string GrievanceCatName { get; set; }
        public string GrievanceSubCatName { get; set; }
        
        [Required(ErrorMessage = "State is required")]
        [RegularExpression("^(?!0$).*", ErrorMessage = "Please select a State.")]
        public int StateCode { get; set; }
        public string StateName { get; set; }

        [Required(ErrorMessage = "District is required")]
        [RegularExpression("^(?!0$).*", ErrorMessage = "Please select a District.")]
        public int DistrictCode { get; set; }
        public string DistrictName { get; set; }
        [Required(ErrorMessage = "District is required")]
        public int BlockCode { get; set; }
        public string BlockName { get; set; }


        [Required(ErrorMessage = "Grievance Details are required")]
        [MinLength(1, ErrorMessage = "Grievance cannot be empty")]
        public string GrievanceDetails { get; set; }
        public string InternalFileName { get; set; }

        public IFormFile ExternalFile { get; set; }
        public string ExternalFileName { get; set; }

        public Common.EnumComman.GrievanceStatus Status { get; set; }
        [Required(ErrorMessage = "Grievance Officer User ID is required")]
        public int GrievanceOfficerUserID { get; set; }
        
    }
}
