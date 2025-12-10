using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.ViewModel
{
    public class VMUsers
    {      
        //public Users GetUserBy { get; set; } =new Users();
        public Users GetUsers { get; set; }
        public States GetStates { get; set; }
        public Districts GetDistricts { get; set; }
        public ApplicantType GetApplicantType { get; set; }

    }
}
