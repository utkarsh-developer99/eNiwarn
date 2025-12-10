using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common.SelfCompliance
{
    public class RaiseQuerySelfInspection
    {
        public Guid RaiseQuerySelfInspectionId { get; set; }
        public long ApplicationCode { get; set; }
        public long? RefAppCode { get; set; }
        public string RefNOCNumber { get; set; }
        public int SelfInspectionHeadId { get; set; }
        public string QueryRemarks { get; set; }
        public bool EO_IsRaisedQuery { get; set; }
        public bool? EO_IsRaisedQueryVerified { get; set; }
        public string? EO_VerifiedRemarks { get; set; }
        public long QueryRaisedBy { get; set; }
        public string QueryRaisedByEmail { get; set; }
        public string QueryRaisedByName { get; set; }
        public long? QueryResponseByPP { get; set; }
        public string QueryResponseByPPEmail { get; set; }
        public string QueryResponseByPPName { get; set; }
        public string? ResponseRemarks { get; set; }
        public string Name { get; set; }
       
        public string ActionName { get; set; }
        public int SelfInspectionAction { get; set; }
        public string ControllerName { get; set; }
        public string Description { get; set; }
        
        public DateTime QueryRaiseDate { get; set; }
       
       
        public DateTime? ResponseDate { get; set; }
        public bool? ResponseStatus { get; set; }
        public bool IsActive { get; set; }
       
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string? DecodeId { get; set; } 

    }
}
