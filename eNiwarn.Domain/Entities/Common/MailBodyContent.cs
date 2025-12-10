using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class MailBodyContent : CommonDateByOn
    {
        public int Id { get; set; }
        public string MailType { get; set; }
        public string TemplateBody { get; set; }
        public string Description { get; set; }
    }
}
