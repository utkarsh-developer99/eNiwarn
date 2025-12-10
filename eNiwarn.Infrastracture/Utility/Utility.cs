using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Utility
{
    internal class Utility
    {
        public static class ConnectionString
        {

           //  private static string cName = "Server=DESKTOP-JHUR9L0\\MSSQLSERVER01;Database=eNiwarn;Trusted_Connection=True;TrustServerCertificate=True;";//"Data Source=.; Initial Catalog=eNiwarn;User ID=sa;Password=Anil@321";

           // private static string cName = "Server=DESKTOP-JHUR9L0\\MSSQLSERVER01;Database=eNiwarn;Trusted_Connection=True;TrustServerCertificate=True;";//"Data Source=.; Initial Catalog=eNiwarn;User ID=sa;Password=Anil@321";

            private static string cName = "Server=DESKTOP-I6C8NJE;Database=eNiwarn;Trusted_Connection=True;TrustServerCertificate=True;";//"Data Source=.; Initial Catalog=eNiwarn;User ID=sa;Password=Anil@321";
            //private static string cName = "Server=DESKTOP-KUO0655;Database=eNiwarn;Trusted_Connection=True;TrustServerCertificate=True;";//"Data Source=.; Initial Catalog=eNiwarn;User ID=sa;Password=Anil@321";
            public static string CName
            {
                get => cName;
            }
        }
    }
}
