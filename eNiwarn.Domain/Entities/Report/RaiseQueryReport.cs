using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Report
{
    public class RaiseQueryReport
    {
        /// <summary>
        /// Parent ID
        /// </summary>

        public long? PId { get; set; }
        public long? AppMovementHistoryID { get; set; }
        public long? ApplicationCode { get; set; }
        public DateTime? QueryDate { get; set; }
        public DateTime? ResponseDate { get; set; }
        public DateTime? EOActionDate { get; set; }
        /// <summary>
        /// Child ID
        /// </summary>
        public long? CID { get; set; }
        public string? QueryType { get; set; }
        public string? QueryRemarks { get; set; }
        public string? AttachmentName { get; set; }
        public string? OldFile { get; set; }
        public string? QueryResponse { get; set; }
        public string? NewAttachmentName { get; set; }
        public string? NewFile { get; set; }
        public string? EoRemarks { get; set; }
        public string? EoAction { get; set; }
    }
}
