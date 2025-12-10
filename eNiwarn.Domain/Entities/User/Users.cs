using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.User
{
    public class Users : CommonDateByOn
    {
        public long UserID { get; set; }
        public int? ApplicantTypeCode { get; set; }
        public string? ApplicantTypeName { get; set; }
        public string? StateName { get; set; }
        public string? DistrictName { get; set; }
        public string? FirstName { get; set; }
        public string? CompanyName { get; set; }
        public string? LastName { get; set; }
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? Mobile { get; set; } 
        [Required]
        public string? PANCardNo { get; set; }
        public DateTime? LastLogin { get; set; } = DateTime.Now;
        public string? AddressLine1 { get; set; } 
        public string? AddressLine2 { get; set; } 
        public string? AddressLine3 { get; set; }

        public int? StateCode { get; set; }
        public int? DistrictCode { get; set; }
        //[Required(ErrorMessage = "Zip is Required")]
        //[RegularExpression(@"^\d{5}(-\d{4})?$", ErrorMessage = "Invalid Zip")]
        public int? PinCode { get; set; }
        public string? Gender { get; set; }
        public string? SMSOTP { get; set; }
        public string? EmailOTP { get; set; }
        public Base.Comman.RoleID Role { get; set; }
        public int RoleID { get; set; }
        public string? PasswordHash { get; set; }
        public bool EmailValid { get; set; }       

        [Required(ErrorMessage = "Password is required.")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Confirmation Password is required.")]
        [Compare("Password", ErrorMessage = "Password and Confirmation Password must match.")]
        public string? ConfirmPassword { get; set; }

		[Required(ErrorMessage = "Old Password is required.")]
		public string? OldPassword { get; set; }

		public bool KeepLoggedIn { get; set; }

        public string? strMessage { get; set; }
        public string? flag { get; set; }
        public string? isactive { get; set; }


    }
}
