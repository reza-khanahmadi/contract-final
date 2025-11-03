using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models
{
    public class AppUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PersonnelId { get; set; }
        public bool IsActive { get; set; }


        public string DepartmentId { get; set; }
        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }

        public virtual ICollection<Contract>? Contracts { get; set; }
        public virtual ICollection<OldContracts>? OldContracts { get; set; }
        public virtual ICollection<Supplement>? Supplements { get; set; }
    }
}
