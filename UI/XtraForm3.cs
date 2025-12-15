using Business;
using DataAccess;
using DevExpress.XtraEditors;
using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class XtraForm3 : DevExpress.XtraEditors.XtraForm
    {
        private int _kisiID;

        public XtraForm3(int kisiID)
        {
            InitializeComponent();
            _kisiID = kisiID;
        }

        private void labelControl1_Click(object sender, EventArgs e)
        {

        }

        private async void XtraForm3_Load(object sender, EventArgs e)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbCon>();
            optionsBuilder.UseSqlServer("Server=DESKTOP-TMC5GOI\\SQLEXPRESS;Database=Genel;Trusted_Connection=True;TrustServerCertificate=True;");

            using var context = new AppDbCon(optionsBuilder.Options);
            var kitapService = new KitapService(context);

            var kitaplar = await kitapService.GetAllKitaplarAsync();
            dataGridView1.DataSource = kitaplar;

            await LoadUserBooksAsync();
        }

        private async Task LoadUserBooksAsync()
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbCon>();
            optionsBuilder.UseSqlServer("Server=DESKTOP-TMC5GOI\\SQLEXPRESS;Database=Genel;Trusted_Connection=True;TrustServerCertificate=True;");

            using var context = new AppDbCon(optionsBuilder.Options);

            var oduncKitaplar = await context.OduncKitaplar
                .Where(o => o.KisiID == _kisiID)
                .Select(o => new
                {
                    o.OduncId,
                    o.Kitap.KitapAdi,
                    o.Kitap.Yazar,
                    o.Kitap.Yayinevi,
                    OduncAlmaTarihi = o.ÖdüncAlmaTarihi,        // veritabanındaki gerçek değer
                    OduncVermeTarihi = o.ÖdüncVermeTarihi
                })
                .ToListAsync();

            dataGridView2.DataSource = oduncKitaplar;
        }

        private async void simpleButton2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Lütfen bir kitap seçin!");
                return;
            }

            int secilenKitapId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["KitapID"].Value);

            var optionsBuilder = new DbContextOptionsBuilder<AppDbCon>();
            optionsBuilder.UseSqlServer("Server=DESKTOP-TMC5GOI\\SQLEXPRESS;Database=Genel;Trusted_Connection=True;TrustServerCertificate=True;");

            using var context = new AppDbCon(optionsBuilder.Options);

            var odunc = new OduncTablo
            {
                KitapID = secilenKitapId,
                KisiID = _kisiID,
                ÖdüncAlmaTarihi = DateTime.Now
            };

            context.OduncKitaplar.Add(odunc);

            var kitap = await context.Kitaplar.FirstOrDefaultAsync(k => k.KitapID == secilenKitapId);
            if (kitap != null && kitap.Stok > 0)
            {
                kitap.Stok -= 1;
            }

            await context.SaveChangesAsync();

            await LoadUserBooksAsync();

            MessageBox.Show("Kitap ödünç alındı!");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private async void simpleButton3_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Lütfen iade edilecek kitabı seçin!");
                return;
            }

            int oduncId = Convert.ToInt32(dataGridView2.CurrentRow.Cells["OduncId"].Value);

            var optionsBuilder = new DbContextOptionsBuilder<AppDbCon>();
            optionsBuilder.UseSqlServer("Server=DESKTOP-TMC5GOI\\SQLEXPRESS;Database=Genel;Trusted_Connection=True;TrustServerCertificate=True;");

            using var context = new AppDbCon(optionsBuilder.Options);

            var odunc = await context.OduncKitaplar
                .Include(o => o.Kitap)
                .FirstOrDefaultAsync(o => o.OduncId == oduncId);

            if (odunc == null)
            {
                MessageBox.Show("Seçilen ödünç kaydı bulunamadı!");
                return;
            }

            // Kitap stokunu 1 artır
            if (odunc.Kitap != null)
            {
                odunc.Kitap.Stok += 1;
            }

            // Odunc kaydını sil
            context.OduncKitaplar.Remove(odunc);

            await context.SaveChangesAsync();

            // Grid2’yi tekrar yükle
            await LoadUserBooksAsync();

            MessageBox.Show("Kitap iade edildi!");
        }

        private async void simpleButton4_Click(object sender, EventArgs e)
        {
            {
                if (dataGridView2.CurrentRow == null)
                {
                    MessageBox.Show("Lütfen süresini uzatmak istediğiniz kitabı seçin!");
                    return;
                }

                int oduncId = Convert.ToInt32(dataGridView2.CurrentRow.Cells["OduncId"].Value);

                var optionsBuilder = new DbContextOptionsBuilder<AppDbCon>();
                optionsBuilder.UseSqlServer("Server=DESKTOP-TMC5GOI\\SQLEXPRESS;Database=Genel;Trusted_Connection=True;TrustServerCertificate=True;");

                using var context = new AppDbCon(optionsBuilder.Options);

                var odunc = await context.OduncKitaplar
                    .FirstOrDefaultAsync(o => o.OduncId == oduncId);

                if (odunc == null)
                {
                    MessageBox.Show("Seçilen ödünç kaydı bulunamadı!");
                    return;
                }

                // Ödünç verme tarihini 7 gün ileri al
                if (odunc.ÖdüncVermeTarihi == null)
                {
                    odunc.ÖdüncVermeTarihi = DateTime.Now.AddDays(7);
                }
                else
                {
                    odunc.ÖdüncVermeTarihi = odunc.ÖdüncVermeTarihi.Value.AddDays(7);
                }

                await context.SaveChangesAsync();

                // Grid2'yi tekrar yükle
                await LoadUserBooksAsync();

                MessageBox.Show("Ödünç süresi 7 gün uzatıldı!");
            }
        }

        private async void simpleButton1_Click(object sender, EventArgs e)
        {
            {
                string aramaKelimesi = textBox1.Text.Trim();

                var optionsBuilder = new DbContextOptionsBuilder<AppDbCon>();
                optionsBuilder.UseSqlServer("Server=DESKTOP-TMC5GOI\\SQLEXPRESS;Database=Genel;Trusted_Connection=True;TrustServerCertificate=True;");

                using var context = new AppDbCon(optionsBuilder.Options);

                var kitapService = new KitapService(context);
                var kitaplar = await kitapService.GetAllKitaplarAsync();

                // Arama kelimesine göre filtrele
                var filtreliKitaplar = kitaplar
                    .Where(k => k.KitapAdi.Contains(aramaKelimesi, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                dataGridView1.DataSource = filtreliKitaplar;
            }
        }
    }
}
