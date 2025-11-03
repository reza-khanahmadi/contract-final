using DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.ViewModels
{
    public class CombinedContractViewModel
    {
        public string? Id { get; set; }
        public string? SourceType { get; set; } // "New" یا "Old"
        public string? Title { get; set; }
        public string? ContractNumber { get; set; }
        public string? Party1 { get; set; }
        public string? CustomersId { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public decimal? Amount { get; set; }
        public string? AmountString { get; set; }
        public string? Status { get; set; }
        public string? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public string? ContractType { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? AuthorName { get; set; }

        public string DetailsUrl { get; set; }
        // اضافه کردن وضعیت الحاقیه
        public bool HasSupplements { get; set; }
        public int SupplementsCount { get; set; }

        // برای جستجو
        public string SearchText { get; set; }
    }
}
