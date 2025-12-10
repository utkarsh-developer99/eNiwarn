using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class CommonAttachment : CommonDateByOn
    {
        public int AttCode { get; set; }
        public int AttCodeForRefernece { get; set; }
        public string AttName { get; set; }
        public string AttShortName { get; set; }
        public int AppTypeCode { get; set; }
        public int AppPurposeCode { get; set; }
        public string IsRequired { get; set; }
        public string IsGreaterThan10kld { get; set; }
    }
}
