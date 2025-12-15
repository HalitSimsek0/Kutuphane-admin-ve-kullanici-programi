using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class OduncTablo
    {
        [Key]
        public int OduncId { get; set; }
        public int KitapID { get; set; }
        public int KisiID { get; set; }
        public DateTime? ÖdüncAlmaTarihi { get; set; } = DateTime.Now;
        public DateTime? ÖdüncVermeTarihi { get; set; }
        public virtual KitapTablo Kitap { get; set; }
        public virtual KisiTablo Kisi { get; set; }
    }
}
