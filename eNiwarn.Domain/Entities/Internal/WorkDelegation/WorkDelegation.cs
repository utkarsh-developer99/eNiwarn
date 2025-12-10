using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal.WorkDelegation
{
    public class WorkDelegation
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public int OfficeID { get;set; }
        public string UserName { get; set; }
        public string Designation { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime FromDate { get; set;}
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ToDate { get; set; } 
        public string Remarks { get; set; }
        public long CreateBy { get; set; }
        public DateTime CreationOn { get; set; }
        [Required]
        public bool? IsApproved { get; set; }
        [Required]
        public long? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        [Required]
        public string? ApprovalRemarks { get; set; }
        public string? DelegationPassword { get; set; }
        [Required]
        public long? AssignUserId { get; set; }
        public string? AssignUserName { get; set; }
        public string? AssignUserEmail { get; set; }
        public string? AssignUserMobile { get; set; }
        public string QueryType { get; set; }
        public string? ApprovedByUserName { get;set; }
        public string? ApprovedByUserMobile { get; set; }
    }
}
