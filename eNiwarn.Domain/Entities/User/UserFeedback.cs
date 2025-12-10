using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Helpers;

namespace eNiwarn.Domain.Entities.User
{
    public class UserFeedback : CommonDateByOn
    {
        public int FeedbackID { get; set; }      
        public string? FirstName { get; set; }
       
        public string? LastName { get; set; }
        [Required]
        public string? Email { get; set; }
        [Required]               
        public long? PhoneNumber { get; set; }
        public string? UserMessage { get; set; }

        public string? Captcha { get; set; }
        [Required]
        public float? Bhunir_rating { get; set; }
        public DateTime? CreatedOn { get; set; }


    }
}
