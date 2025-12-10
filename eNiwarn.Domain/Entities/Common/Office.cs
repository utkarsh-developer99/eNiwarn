using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class Office : CommonDateByOn
    {
        public int OfficeID { get; set; }

        public int OfficeTypeID { get; set; }   
        public string OfficeTypeName { get; set; }
        public string OfficeName { get; set;}
        public string StateName { get; set;}
        public string DistrictName { get; set;}

        public int StateCode { get; set; }  
        public int DistrictCode { get; set; }
        public string PinCode { get; set; }
        public string EmailID { get; set; }
        public string MobileNumber { get; set; }
        public string AuthorisedOfficer { get; set; }
        public string Address { get; set; }
    }
     
       
    
}
