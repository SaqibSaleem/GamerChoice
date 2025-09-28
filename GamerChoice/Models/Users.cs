using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class IdentityUsers : IdentityUser
    { 
        public string User_name { get; set; }
        public string UserType { get; set; }
        public bool IsBlocked { get; set; } = false;
    }
}
