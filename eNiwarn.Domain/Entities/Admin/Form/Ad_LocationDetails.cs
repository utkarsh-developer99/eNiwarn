using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Admin.Form
{
    public class Ad_LocationDetails : CommonDateByOn
    {
        public int LocationDetailsCode { get; set; }
        public int StateCode { get; set; }
        public bool DivChecked { get; set; }

        public bool Address { get; set; }
        public bool State { get; set; }
        public bool District { get; set; }
        public bool SubDistrict { get; set; }
        public bool Village { get; set; }
        public bool Town { get; set; }
        public bool Latitude { get; set; }
        public bool Longitude { get; set; }
        public bool MSME { get; set; }


        public bool WetLandArea { get; set; }
        public bool MSMEType { get; set; }
        public bool GroundWaterUtilization { get; set; }
        public bool NOCObtained { get; set; }
        public bool DateOfCommencement { get; set; }


    }
}
