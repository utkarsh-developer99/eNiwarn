using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal.UsersAndRole
{
    public class Users_Internal: CommonDateByOn
    {

        [DisplayName("User Role")]
        [Required]
        public List<Int32> RoleID { get; set; }
        [Required]
        [DisplayName("User Id")]
        public long UserID { get; set; }
        [Required(ErrorMessage = "You must Select a Office Location")]
        [DisplayName("Office ID")]
        public int OfficeID { get; set; }
        [Required(ErrorMessage = "You must provide a User Name")]
        [DisplayName("User Name")]
        public string UserName { get; set; }
        public int OfficeTypeID { get; set; }

        [Required(ErrorMessage = "You must provide a User Password")]
        [DisplayName("Password")]
        [DataType(DataType.Password)]
        public string PasswordHash { get; set; }
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "You must provide a User Confirm Password")]
        [DisplayName("Confirm Password")]
        [DataType(DataType.Password)]
        [Compare("PasswordHash")]
        public string ConfirmPassword { get; set; }

        [DisplayName("Office Name")]
        public string OfficeName { get; set; }
        [Required(ErrorMessage = "You must provide a Designation")]
        [DisplayName("User Designation")]
        public string Designation { get; set; }
        [Required(ErrorMessage = "You must provide a Email")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }
        [Required(ErrorMessage = "You must provide a phone number")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$", ErrorMessage = "Not a valid phone number")]
        public string Mobile { get; set; }
        [Required]
        public bool isDeleted { get; set; }
        public string Action { get; set; }
        public DateTime LastLogin { get; set; }
        public string SystemIP { get; set; }
        [DisplayName("User Role")]
        [Required(ErrorMessage = "You must Select one user role")]

        public string EmailOTP { get; set; }
        public string SMSOTP { get; set; }
        public string  Query { get; set; }
        public string  EACStatus { get; set; }
        public string UserDetails { get { return UserName + " [" + Designation + "]"; } }
        public List<UserRole> Roles { get; set; }
        public string? RoleShortName { get; set; }
        public string? ActiveStatus { get; set; }
		public string? ToUser { get; set; }
		public string? FromUser { get; set; }

        public string? Role { get; set; }
		public string? flag { get; set; }
		public string? Password { get; set; }
		public Users_Internal()
        {
            RoleID = new List<Int32>();
            Roles = new List<UserRole>();
           
        }
    }
}
