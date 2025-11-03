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
    public class Contract
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required(ErrorMessage = "عنوان قرارداد الزامی است")]
        [StringLength(200, ErrorMessage = "عنوان نمی‌تواند بیشتر از 200 کاراکتر باشد")]
        public string Title { get; set; }

        [Required(ErrorMessage = "شماره قرارداد الزامی است")]
        [StringLength(50, ErrorMessage = "شماره قرارداد نمی‌تواند بیشتر از 50 کاراکتر باشد")]
        public string ContractNumber { get; set; }

        [Required(ErrorMessage = "طرف اول قرارداد الزامی است")]
        [StringLength(100, ErrorMessage = "نام طرف اول نمی‌تواند بیشتر از 100 کاراکتر باشد")]
        public string Party1 { get; set; }

        //[Required(ErrorMessage = "طرف دوم قرارداد الزامی است")]
        //[StringLength(100, ErrorMessage = "نام طرف دوم نمی‌تواند بیشتر از 100 کاراکتر باشد")]
        public string CustomersId { get; set; }


        [ForeignKey("CustomersId")]
        public Customers? Customers { get; set; }

        
        public string StartDate { get; set; }

 
        public string? EndDate { get; set; }

        [Required(ErrorMessage = "مبلغ قرارداد الزامی است")]
        [Range(0, double.MaxValue, ErrorMessage = "مبلغ باید عدد مثبت باشد")]
        public decimal Amount { get; set; }

    

        public string? Description { get; set; }

        [StringLength(20)]
        public string? Status { get; set; } = "فعال";

        public DateTime? CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public string DepartmentId { get; set; }
        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }



        public string? ContractPeriod { get; set; }
        public string? ContractDate { get; set; }
        public string? ContractType { get; set; }
        public string? DescriptionOfContractPeriod { get; set; }
        public string? ContractCost { get; set; }
        public string? NatureContract { get; set; }
        public string? Presenter { get; set; }
        public string? ExecutiveSupervisor { get; set; }
        public string? ExecutiveSupervisorMobile { get; set; }
        public string? Employer { get; set; }
        public string? EmployerSupervisor { get; set; }
        public string? EmployerSupervisorMobile { get; set; }
        public string? WarningDescription { get; set; }
        public string? AlertDate { get; set; }
        //public string? Description { get; set; }
        public string? ContractFile { get; set; }
        public string? SymbolName { get; set; }
        public string? MaturityOfBonds { get; set; }
        public string? NominalRate { get; set; }
        public string? MaintenanceFee { get; set; }
        public string? BondsNumber { get; set; }
        public string? BondsPrice { get; set; }
        public string? RedemptionPrice { get; set; }

        [ValidateNever]
        public string AuthorId { get; set; }
        public AppUser? Author { get; set; }

        // ارتباط با فایل‌های پیوست
        public virtual ICollection<ContractAttachment>? Attachments { get; set; }
        public virtual ICollection<Supplement>? Supplements { get; set; }



    }
}
