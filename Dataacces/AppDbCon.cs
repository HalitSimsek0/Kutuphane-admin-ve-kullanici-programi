using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public class AppDbCon : DbContext
    {
         public AppDbCon(DbContextOptions<AppDbCon> options) : base(options)
        {
        }

         public AppDbCon() { }

        public DbSet<KisiTablo> Kisiler { get; set; }
        public DbSet<KitapTablo> Kitaplar { get; set; }
        public DbSet<OduncTablo> OduncKitaplar { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                 optionsBuilder.UseSqlServer(
                    "Server=DESKTOP-TMC5GOI\\SQLEXPRESS;Database=Genel;Trusted_Connection=True;TrustServerCertificate=True;"
                );
            }
        }
    }
}
