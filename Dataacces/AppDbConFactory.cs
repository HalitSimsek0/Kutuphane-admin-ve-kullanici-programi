using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DataAccess
{
    public class AppDbConFactory : IDesignTimeDbContextFactory<AppDbCon>
    {
        public AppDbCon CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbCon>();
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-TMC5GOI\SQLEXPRESS;Database=Genel;Trusted_Connection=True;TrustServerCertificate=True;");
            return new AppDbCon(optionsBuilder.Options);
        }
    }
    
    }

