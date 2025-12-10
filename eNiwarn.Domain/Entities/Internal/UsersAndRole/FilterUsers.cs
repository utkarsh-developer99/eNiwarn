using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal.UsersAndRole
{
    public class FilterUsers
    {
        public IEnumerable< Users_Internal> ListOfUsers { get; set; }
        public int StateCode { get; set; }
        public int OfficeCode { get; set; }
        public FilterUsers()
        {
            ListOfUsers = new List<Users_Internal>();
        }
    }
}
