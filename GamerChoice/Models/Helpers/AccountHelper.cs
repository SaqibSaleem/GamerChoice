using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.Helpers
{
    public class AccountHelper
    {
        public string  Email { get; set; }
        public string  NewEmail { get; set; }
        public string  Password { get; set; }
        public string  UserName { get; set; }
        public string  UserType { get; set; }   
        public bool?  IsBlocked { get; set; }
    }
}
