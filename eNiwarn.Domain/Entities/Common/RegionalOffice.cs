using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class RegionalOffice : CommonDateByOn
    {
        public int RegionalOffCode { get; set; }
        public string RegionalOffName { get; set; }
        public string RegionalOffShortName { get; set; }
        public string AuthorisedOfficer { get; set; }
        public string AddressLine { get; set; }
        public int AddressStateCode { get; set; }
        public string StateName { get; set; }
        public int AddressDistrictCode { get; set; }
        public string DistrictName { get; set; }
        public int PinCode { get; set; }
        public string EmailID { get; set; }
        public string MobileNumber { get; set; }

    }
}
