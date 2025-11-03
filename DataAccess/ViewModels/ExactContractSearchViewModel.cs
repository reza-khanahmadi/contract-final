using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.ViewModels
{
    public class ExactContractSearchViewModel
    {
        [Required(ErrorMessage = "شماره قرارداد الزامی است")]
        [Display(Name = "شماره قرارداد")]
        public string ContractNumber { get; set; }

        public ContractSearchResult Result { get; set; }
        public bool HasSearched { get; set; }
        public string Message { get; set; }
    }
}
