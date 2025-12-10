using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class Inst_Ministry:CommonDateByOn
    {
        public int Id { get; set; }
        public int GovernmentId { get; set; }
        public string Govermentname { get; set; }
        public string Name { get; set; }
        public string NameInHindi { get; set; }
        public string Address { get; set; }
        public string AddressInHindi { get; set; }
        public string ContactPersonName { get; set; }
        public string ContactPersonNameInHindi { get; set; }
        public string Email { get; set; }
        public string ContactNo { get;set; }
        public string WebsiteUrl { get; set; }
        public string? ImagePath { get;set; }
        public string FaceBookLink { get;set; }
        public string TwitterLink { get;set; }
        public string InstagramLink { get;set; }
        public bool IsDeleted { get; set; }

    }
}
