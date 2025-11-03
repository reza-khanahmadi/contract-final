using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models
{
    public class Department
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string DepartmentName { get; set; }

        public virtual ICollection<Contract>? Contracts { get; set; }
        public virtual ICollection<OldContracts>? OldContracts { get; set; }
        public virtual ICollection<AppUser>? AppUsers { get; set; }
    }
}
