using eNiwarn.Domain.Entities.Common;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace eNiwarn.Domain.Entities.PP
{
    public class AdditionalAttachments : CommonDateByOn
	{

        public long AdditionalAttachmentId { get; set; }
        public long ApplicationCode { get; set; }
        public int AdditionalDocumentCategoryId { get; set; }
        public string Remarks { get; set; }
		public IFormFile? AdditionAttachement { get; set; }
		public string FilePath { get; set; }
        public string? AdditionalDocumentCategoryName {  get; set; }
		public bool isActive { get; set; }
        public bool IsDeleted { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long ModifyBy { get; set; }
        public DateTime ModifyOn { get; set; }

    }

}
