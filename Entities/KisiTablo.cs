using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class KisiTablo
    {
        [Key]
        public int KisiID { get; set; }
        public String Ad { get; set; }
        public String Soyad { get; set; }
        public String Tc { get; set; }
        public String Telefon { get; set; }
        [Browsable(false)]
        public virtual ICollection<OduncTablo> ÖdüncKitaplar { get; set; }
        public RolTuru Rol { get; set; } = RolTuru.KULLANICI;
    }
    public enum RolTuru
    {
        PERSONEL,
        KULLANICI
    }
}
