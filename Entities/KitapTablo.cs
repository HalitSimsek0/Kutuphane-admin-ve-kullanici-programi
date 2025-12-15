using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class KitapTablo
    {
        [Key]
        public int KitapID { get; set; }
        public String KitapAdi { get; set; }
        public String Yazar { get; set; }
        public String Yayinevi { get; set; }
        public int Stok { get; set; }
        public int SayfaSayisi { get; set; }
        [Browsable(false)]
        public virtual ICollection<OduncTablo> ÖdüncVerenler { get; set; }
    }
}
