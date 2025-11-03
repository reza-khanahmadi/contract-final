using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.ViewModels
{
    public class SeparateContractSearchViewModel
    {
        [Display(Name = "شماره قرارداد")]
        public string ContractNumber { get; set; }

        [Display(Name = "عنوان قرارداد")]
        public string Title { get; set; }

        [Display(Name = "طرف اول")]
        public string Party1 { get; set; }

        [Display(Name = "طرف دوم")]
        public string? Employer { get; set; }

        [Display(Name = "نوع قرارداد")]
        public string ContractType { get; set; }

        public string SearchType { get; set; } // "New", "Old", "Both"
        public List<ContractSearchResult> Results { get; set; } = new List<ContractSearchResult>();
        public bool HasSearched { get; set; }
        public string Message { get; set; }
    }
}
