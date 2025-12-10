using eNiwarn.Domain.Entities.Common;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class UserHelpDesk : CommonDateByOn
	{
		public long Id { get; set; }
		public long HelpDeskId { get; set; }
        public long ApplicationCode { get; set; }
        public string? ApplicationNumber { get; set; }
        [Required(ErrorMessage = "Please fill the Issue Name.")]
        public string IssueName { get; set; }
	
		public string? Module { get; set; }
		[DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
		public DateTime? QueryDate { get; set; } = DateTime.Now;
		public DateTime? ResponseDate { get; set; }
		public int? CreatedBy { get; set; }
		public DateTime? CreatedOn { get; set; } = DateTime.Now;
		public DateTime? ModifiedDate { get; set; }
		public bool? IsActive { get; set; }
		public string? Status { get; set; }
		[Required(ErrorMessage = "Please fill the Issue Detail.")]
		public string? Remark { get; set; }    
        
        public string? IssueLink { get; set; }
        
        public IFormFile? Attachment { get; set; }
        public string? FilePath { get; set; }
		public DateTime? ReadDate { get; set; }
		public string? ReadBy { get; set; }
		public long ReturnDeskID {  get; set; }
		[Required(ErrorMessage = "Please select the Application Code/Number Type.")]
		public int? ActionId { get; set; }
		public int? UserTypeId {  get; set; }
		public int? CategoryId { get; set; }
		public string? IssueTicketId { get; set; }
        public string? EmailID { get; set; }
		public string? From_UserType { get; set; }
		public string? NICFilePath { get; set; }
		public string? NICRemarks { get; set; }
		public string? FromUserName { get; set; }
		public string? ToUserName { get; set; }
		public string? UserType { get; set; }//
		public string? ComplaintType { get; set; }
        public string? ToUserId { get; set; }
        public string? CloseUserName { get; set; }
		public List<UserHelpDesk_Detail> UserHelpDeskDetails { get; set; } = new List<UserHelpDesk_Detail>();

	}
}
