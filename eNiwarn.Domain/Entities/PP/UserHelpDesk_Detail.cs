using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
	public class UserHelpDesk_Detail
	{
		public int Id { get; set; }
		public long? HelpDeskId { get; set; }
		public int From_UserType { get; set; }
		public long From_UserId { get; set; }
		public long To_UserId { get; set; }
		[DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
		public DateTime ResponseDate { get; set; }
		public int? To_UserType { get; set; }
		public int? ActionId { get; set; }
		public string FilePath { get; set; }
		public string? Remark { get; set; }
		public string? FromUserName { get; set; }
		public string? ToUserName { get; set; }
		public string? FromUserType { get; set; }
		public string? ToUserType { get; set; }
		public string? Status { get; set; }



	}

}
