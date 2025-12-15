using DataAccess;
using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
    public class KitapService
    {
        private readonly AppDbCon _context;

        public KitapService(AppDbCon context)
        {
            _context = context;
        }
        public async Task AddKitapAsync(KitapTablo kitap)
        {
            await _context.Kitaplar.AddAsync(kitap);
            await _context.SaveChangesAsync();
        }
        public async Task<List<KitapTablo>> GetAllKitaplarAsync()
        {
            return await _context.Kitaplar.ToListAsync();
        }
        public async Task<KitapTablo> GetKitapByIdAsync(int id)
        {
            return await _context.Kitaplar.FindAsync(id);
        }
        public async Task <List<KitapTablo>> SearchKitaplarAsync(string arama)
        {
            return await _context.Kitaplar
                                 .Where(k => k.KitapAdi.Contains(arama) ||
                                             k.Yazar.Contains(arama) ||
                                             k.Yayinevi.Contains(arama))
                                 .ToListAsync();
        }
        public async Task DeleteKitapAsync(int kitapId)
        {
            var kitap = await _context.Kitaplar.FindAsync(kitapId);
            if (kitap != null)
            {
                _context.Kitaplar.Remove(kitap);
                await _context.SaveChangesAsync();
            }
        }
    }
}
