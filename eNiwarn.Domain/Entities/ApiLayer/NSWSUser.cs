using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.ApiLayer
{
    public class NSWSUser
    {
        public string InvestorSwsId { get; set; }
        public string InvestorReqId { get; set; }
        public string ProjectId { get; set; }
        public string ApprovalId { get; set; }
        public string UserFirstName { get; set; }
        public string UserLastName { get; set; }
        public string CompanyName { get; set; }
        public string CompanyEmailId { get; set; }
        public string CompanyMobileNumber { get; set; }
        public string CompanyPanNumber { get; set; }
        public string CompanyGstNumber { get; set; }
        public string CompanyAddress { get; set; }       
        public int CompanyStateId { get; set; }
        public int CompanyDistrictId { get; set; }
        public int CompanyPinCode { get; set; }

        public string? ErrorMessage { get; set; }
        public long? OutputID { get; set; }




    }
}