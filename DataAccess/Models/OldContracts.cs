using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models
{
    public class OldContracts
    {
        public string Id { get; set; }

        public string? ContractType { get; set; }
        public string? ContractSubject { get; set; }
        public string ContractNumber { get; set; }

        public string? Title { get; set; }

        public string DepartmentId { get; set; }
        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }


        public string? StartDate { get; set; }


        public string? EndDate { get; set; }


        public string? ContractPeriod { get; set; }
        public string? DescriptionOfContractPeriod { get; set; }

        public string? Amount { get; set; }
        public string? NatureContract { get; set; }

        public string? Presenter { get; set; }
        public string? ExecutiveSupervisor { get; set; }
        public string? ExecutiveSupervisorMobile { get; set; }
        public string? Employer { get; set; }
        public string? EmployerSupervisor { get; set; }
        public string? EmployerSupervisorMobile { get; set; }
        public string? WarningDescription { get; set; }
        public string? AlertDate { get; set; }
        public string? Description { get; set; }
        public string? ContractFile { get; set; }
        public string? SymbolName { get; set; }
        public string? MaturityOfBonds { get; set; }
        public string? NominalRate { get; set; }
        public string? MaintenanceFee { get; set; }
        public string? BondsNumber { get; set; }
        public string? BondsPrice { get; set; }
        public string? RedemptionPrice { get; set; }



        public string? ContractDate { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }



        [ValidateNever]
        public string AuthorId { get; set; }
        public AppUser? Author { get; set; }


        //public virtual ICollection<OldSupplements>? OldSupplements { get; set; }
        public virtual ICollection<Supplement>? Supplements { get; set; }

    }
}
