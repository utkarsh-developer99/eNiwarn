using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class ApplicationIndivisualHouseHold
    {
        public long IndividualHouseholdId { get; set; }
        public long ApplicationCode { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Please enter valid integer Number")]
        public int NoOfFamilyMember { get; set; }
        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Please enter valid Number")]
        public decimal WaterRequirementInLtr { get; set; }
        public decimal WaterRequirementInKltr { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
}
