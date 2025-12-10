using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common.SelfCompliance
{
    public class SelfInspectionHead
    {
        
        public int SelfInspectionHeadId { get; set; }
        public long ApplicationCode { get; set; }
        public string Name { get; set; }
        public string ActionName { get; set; }
        public string ControllerName { get; set; }
        public string Description { get; set; }
        public bool isActive { get; set; }
        public int? SelfInspectionAction { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public long? Id {  get; set; }   
        public string? SelfInspectionHeadDesc { get; set; }
        public string? EoRemarks { get; set; }
        public bool? IsRaisedQuery { get; set; }
    }
}
