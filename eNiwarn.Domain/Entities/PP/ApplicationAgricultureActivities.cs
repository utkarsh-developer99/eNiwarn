using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class ApplicationAgricultureActivities
    {
        public long AgricultureActivitiesId { get; set; }
        public long ApplicationCode { get; set; }
        public decimal LandHoldingArea { get; set; }
        public string LandDetailsKhasraNo { get; set; }
        public string GramPanchayatName { get; set; }
        public decimal WaterRequirementKltr { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
}
