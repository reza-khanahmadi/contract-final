using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.ViewModels
{
    public class LoginViewModel
    {
        public string PersonnelId { get; set; }
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
