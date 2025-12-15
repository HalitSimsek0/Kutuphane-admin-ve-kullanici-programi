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
    public class KisiService
    {
        private readonly AppDbCon _context;
        public KisiService(AppDbCon context)
        {
            _context = context;
        }   

        public async Task AddKisiAsync(KisiTablo kisi)
        {
           await _context.Kisiler.AddAsync(kisi);
           await _context.SaveChangesAsync();
        }
        public async Task<List<KisiTablo>> GetAllKisilerAsync()
        {
            return await _context.Kisiler.ToListAsync();
        }
        public async Task<KisiTablo> GetKisiByIdAsync(int id)
        {
            return await _context.Kisiler.FindAsync(id);
        }
        public async Task<List<KisiTablo>> SearchKisilerAsync(string arama)
        {
            return await _context.Kisiler
                                 .Where(k => k.Ad.Contains(arama) ||
                                             k.Soyad.Contains(arama) ||
                                             k.Tc.Contains(arama))
                                 .ToListAsync();
        }

        public async Task DeleteKisiAsync(int kisiId)
        {
            var kisi = await _context.Kisiler.FindAsync(kisiId);
            if (kisi != null)
            {
                _context.Kisiler.Remove(kisi);
                await _context.SaveChangesAsync();
            }
        }
    }
}
