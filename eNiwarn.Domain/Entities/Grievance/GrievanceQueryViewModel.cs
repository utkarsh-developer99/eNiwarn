using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Grievance
{
   
    public class GrievanceQueryViewModel
    {
        public int QueryID { get; set; }
        public string GrievanceRefNumber { get; set; }
        public int QueryRound { get; set; }
        public int RaisedByUserID { get; set; }
        public string RaisedByUserName { get; set; }
        public int RaisedToUserID { get; set; }
        public string RaisedToUserName { get; set; }
        public DateTime RaisedOn { get; set; }
        public string QueryRemarks { get; set; }
        public string InternalQueryFile { get; set; }
        public string ExternalQueryFile { get; set; }
        public bool IsResponded { get; set; }
        public int? RespondedByUserID { get; set; }
        public string RespondedByUserName { get; set; }
        public string ResponseRemarks { get; set; }
        public DateTime? ResponseOn { get; set; }
        public string InternalResponseFile { get; set; }
        public string ExternalResponseFile { get; set; }
    }

}
