using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class UserRole : CommonDateByOn
    {
        [Required]
        public string RoleID { get; set; }
        [Required]
        public string Role { get; set; }
    }
}
