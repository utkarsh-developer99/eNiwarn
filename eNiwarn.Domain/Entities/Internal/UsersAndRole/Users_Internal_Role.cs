using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal.UsersAndRole
{
    public class Users_Internal_Role
    {
        [Required]
        public int UserID { get; set; }
        [Required]
        public int RoleID { get; set; }
    }
}
