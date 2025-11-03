using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models
{
    public class ContractAttachment
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string ContractId { get; set; }

        [Required]
        [StringLength(255)]
        public string FileName { get; set; }

        [StringLength(500)]
        public string OriginalFileName { get; set; }

        [StringLength(50)]
        public string FileType { get; set; }

        public long FileSize { get; set; }

        public DateTime UploadDate { get; set; } = DateTime.Now;

        public string? Description { get; set; }

        // Navigation property
        public virtual Contract Contract { get; set; }
    }
}
