using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models
{
    public class Customers
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string? CompanyType { get; set; }
        public string? ShenaseCodeMelli { get; set; }
        public string? EghtesadiNO { get; set; }
        public string? SabtShenasnamehNO { get; set; }
        public string? Tel { get; set; }
        public string? Email { get; set; }
        public string? PostNo { get; set; }
        public string? Website { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public string Name { get; set; }
        public string? KargahiNo { get; set; }
        public string? TaminNo { get; set; }
        public string? OfficialNewspaperFile { get; set; }
        public string? CartMelliFile { get; set; }
        public string? ShenasnamehFile { get; set; }
        public string? OtherFile { get; set; }
        public DateTime? CreateAt { get; set; } = DateTime.Now;
        public DateTime? UpdateAt { get; set; }

        public string? h_h { get; set; }
        public string? aaa { get; set; }
        public string? bbb { get; set; }
        public string? ccc { get; set; }
        public string? ddd { get; set; }
        public string? eee { get; set; }
        public string? fff { get; set; }


        public virtual ICollection<Contract>? Contracts { get; set; }





    }
}
