using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
    public class OduncService
    {
      public async Task AddOduncAsync(OduncTablo odunc)
        {
            using var context = new DataAccess.AppDbCon();
            await context.OduncKitaplar.AddAsync(odunc);
            await context.SaveChangesAsync();
        }
    }
}
