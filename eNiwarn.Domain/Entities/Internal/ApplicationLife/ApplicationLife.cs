using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal.ApplicationLife
{
    public class ApplicationLife
    {
        public long ApplicationCode { get; set; }
        public string ApplicationNumber { get; set; }

		[DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime StartDate { get; set; }

        public int TotalDaysCount { get; set; }
        public int HolidayCount { get; set; }
        public int? WorkingDaysCount { get; set; }
        public int RaiseQueryDaysCount { get; set; }
    }
}
