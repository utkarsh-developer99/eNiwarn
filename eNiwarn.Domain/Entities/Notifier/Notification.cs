using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Notifier
{
    public class Notification
    {
        public Guid Id { get; set; }
        public long ApplicationCode { get; set; }
        [JsonIgnore]
        public string ApplicationNumber { get; set; }
        [JsonIgnore]
        public string ProjectName { get; set; }
        [JsonIgnore]
        public long PpUserId { get; set; }
        [JsonIgnore]
        public string PpUserEmail { get; set; }
        [JsonIgnore]
        public string PpUserMobile { get; set; }
        [JsonIgnore]
        public string PpUserName { get; set; }
        [JsonIgnore]
        public long InUserId { get; set; }
        [JsonIgnore]
        public string InUserEmail { get; set; }
        [JsonIgnore]
        public string InUserMobile { get; set; }
        [JsonIgnore]
        public string InUserName { get; set; }
        [JsonIgnore]
        public DateTime AddDate { get; set; }
        public bool? IsSmsSend { get; set; }
        public string? SmsResponse { get; set; }
        public bool? IsEmailSend { get; set; }
        public string? EmailResponse { get; set; }
        public string TypeD { get; set; }
        public int? LimitActionId { get; set; }
        public int? LimitStageId { get; set; }
        public string? RDEmail { get; set; }
    }
     
}
