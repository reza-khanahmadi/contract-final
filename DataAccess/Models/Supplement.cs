using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models
{
    public class Supplement
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string? ContractType { get; set; }
        public string? SupplementId { get; set; }
        public string? SupplementNumber { get; set; }
        public string? SupplementSubject { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public string? SupplementPeriod { get; set; }
        public string? DescriptionOfSupplementPeriod { get; set; }
        public string? SupplementCost { get; set; }
        public string? SupplementTitle { get; set; }
        public string? Description { get; set; }
        public string? SymbolName { get; set; }
        public string? BondsNumber { get; set; }
        public string? BondsPrice { get; set; }
        public string? RedemptionPrice { get; set; }
        public string? MaintenanceFee { get; set; }
        public string? MaturityOfBonds { get; set; }
        public string? NominalRate { get; set; }
        public string? SupplementFile { get; set; }

        public DateTime? CreatedAt { get; set; } 
        public DateTime? UpdatedAt { get; set; }

        [ValidateNever]
        public string AuthorId { get; set; }

        [ForeignKey("AuthorId")]
        public AppUser? Author { get; set; }
        //public string? SymbolName { get; set; }

        public string? ContractId { get; set; }
        [ForeignKey("ContractId")]
        public Contract? Contract { get; set; }

        public string? OldContractsId { get; set; }
        [ForeignKey("OldContractsId")]
        public OldContracts? OldContracts { get; set; }
    }
}
