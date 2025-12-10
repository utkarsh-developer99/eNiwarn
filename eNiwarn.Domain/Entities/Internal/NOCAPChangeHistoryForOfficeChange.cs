using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal
{
    public class NOCAPChangeHistoryForOfficeChange
    {
        public long ApplicationCode { get; set; }
        public DateTime ActionDate { get; set; }
        public string? EO_UserName { get; set; }
        public DateTime? EO_CreateDate { get; set; }
        public string? EO_Remarks { get; set; }
        public string? HOD_UserName { get; set; }
        public DateTime? HOD_ApprovedDate { get; set; }
        public string? HOD_Remark { get; set; }
        public string? ActionName { get; set; }
        public string? ApplicationNumber { get; set; }
        public string? ProjectName { get; set; }
    }
}


 						
