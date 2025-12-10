using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Grievance
{
    public class GrievanceAction
    {
        [Required(ErrorMessage = "Grievance Ref Number is required")]
        public string GrievanceRefNumber { get; set; }
        [Required(ErrorMessage = "SN is required")]
        public int ActionHistoryID { get; set; }
        public int? FromUserID { get; set; }
        [Required(ErrorMessage = "ToUserID is required")]
        public int ToUserID { get; set; }
        public int? ForwardTo { get; set; }
        public string Remarks { get; set; }
        public string InternalFileName { get; set; }
        public string ExternalFileName { get; set; }
        public string EncryptedFilePath { get; set; }
        public IFormFile ExternalFile { get; set; }
        public bool ActionFinish { get; set; }
        public Common.EnumComman.GrievanceAction Action { get; set; }

        public DateTime? CreatedOnEx { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? CreatedBy { get; set; }
        public int ParentID { get; set; }

        public DateTime? ModifiedOn { get; set; }
        public int? ModifiedBy { get; set; }

        public Grievance Grievance { get; set; } = new Grievance();
        public string FromUserName { get; set; }
        public string ToUserName { get; set; }
        public string ForwardUserName { get; set; }
        public GrievanceAction()
        {
            GrievanceRefNumber = "";
            Remarks = "";
            InternalFileName = "";
            ExternalFileName = "";
            FromUserName = "";
            ToUserName = "";
            ForwardUserName = "";
            EncryptedFilePath = "";


        }
    }
}
