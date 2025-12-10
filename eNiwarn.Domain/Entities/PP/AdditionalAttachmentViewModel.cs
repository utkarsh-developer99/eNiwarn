using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
	public class AdditionalAttachmentViewModel
	{

		public AdditionalAttachments FormModel { get; set; }
		public IEnumerable<AdditionalAttachments> AttachmentList { get; set; }
		public List<AddDocumentCategory> DocumentCategories { get; set; }
	}
}
