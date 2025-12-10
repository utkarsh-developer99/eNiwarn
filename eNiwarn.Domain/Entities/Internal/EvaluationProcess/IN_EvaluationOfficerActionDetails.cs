using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal.EvaluationProcess
{
    public class IN_EvaluationOfficerActionDetails : CommonDateByOn
    {
        public long IN_EvaluationOfficerActionDetails_ID { get; set; }
        public long ApplicationCode { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string  ActionComment { get; set; }
        
        [Required(ErrorMessage = "Please Enter Comment")]
        public string NotingOfficer { get; set; }
        
        [Required(ErrorMessage ="Please select action")]
        public Int32 ActionStatus { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public Int32 InternalUser_Id { get; set; }  

        public string? StatusName { get; set; }
        public string? EvaluationOfficerName { get; set; }
        public string? FromUser { get; set; }
        public string? EODesignationName { get; set; }
  
        public string? QueryResponseByOfficer { get; set; }
        

		public string? QueryType { get;set; }
		public DateTime QueryRaiseDate { get; set; }		
		public string? FilePath { get;set; }
		public string? AttachmentName { get; set; }
		public string? QueryRemarks { get; set; }
		public DateTime ResponseDate { get; set; }
		public string? NewFilePath { get;set; }
		public string? QueryResponse { get; set; }
		public string? ActionName { get;set; }
		public string? Eo_Remarks { get;set; }
		public int? AttachmentID { get;set; }
		public int? NewAttachmentRefId { get;set; }

        public int StageID { get; set; }
        public string? ForwardUserName { get; set; }
    }
}
