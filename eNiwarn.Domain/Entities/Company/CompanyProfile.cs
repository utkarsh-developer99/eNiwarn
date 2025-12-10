using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Company
{
    public class CompanyProfile : CommonDateByOn
    {
        public long CompanyID { get; set; }
        [Required]
        public long UserID { get; set; }
        [Required]
        public string CompanyName { get; set;}
        [Required]
        public string CompanyMobileNo { get; set; }
        [Required]
        public string CompanyGSTNo { get; set;}
        [Required]
        public string CompanyPANCardNo { get; set;}
        [Required]
        public string CompanyEmail { get; set;}
        [Required]
        public string PostalAddress { get; set;}
        [Required]
        public int StateCode { get; set;}
        public string StateName { get; set;}
        public string DistrictName{ get; set;}
        [Required]
        public int DistrictCode { get; set;}
        [Required]
        public int PinCode { get; set;}
      

    }
}
