using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.ViewModels
{
    public class ContractViewModel
    {


        public string ContractNumber { get; set; }
        public List<ContractSearchResult> Results { get; set; } = new List<ContractSearchResult>();
    }


    public class ContractSearchResult
    {
        public string Id { get; set; }
        public string SourceType { get; set; }
        public string ContractNumber { get; set; }
        public string Title { get; set; }
        public string Party1 { get; set; }
        public string? Employer { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string Status { get; set; }
        public decimal? Amount { get; set; }
        public string AmountString { get; set; }
        public string DepartmentName { get; set; }
        public string? DepartmentId { get; set; }
        public string CustomerName { get; set; }
        public string ContractType { get; set; }
        public string Description { get; set; }
        public string DetailsUrl { get; set; }
        public bool HasSupplements { get; set; }
        public int SupplementsCount { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string ContractDate { get; set; }
    }
}
