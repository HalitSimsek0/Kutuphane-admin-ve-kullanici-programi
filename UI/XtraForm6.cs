using Business;
using DataAccess;
using DevExpress.XtraEditors;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class XtraForm6 : DevExpress.XtraEditors.XtraForm
    {
        public XtraForm6()
        {
            InitializeComponent();

        }

        private void XtraForm6_Load(object sender, EventArgs e)
        {

        }

        private async void simpleButton1_Click(object sender, EventArgs e)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbCon>();
            optionsBuilder.UseSqlServer("Server=DESKTOP-TMC5GOI\\SQLEXPRESS;Database=Genel;Trusted_Connection=True;TrustServerCertificate=True;");

            using var context = new AppDbCon(optionsBuilder.Options);
            var kisiService = new KisiService(context);
            var kitapService = new KitapService(context);

            string aranan = textBox1.Text.Trim();

            var kisiler = await kisiService.SearchKisilerAsync(aranan);
            var kitaplar = await kitapService.SearchKitaplarAsync(aranan);

            var sonuc = kisiler.Select(k => new { ID = k.KisiID, Tip = "Kişi", Ad = k.Ad, Soyad = k.Soyad, Tc = k.Tc, Telefon = k.Telefon })
                  .Concat(kitaplar.Select(k => new { ID = k.KitapID, Tip = "Kitap", Ad = k.KitapAdi, Soyad = k.Yazar, Tc = "", Telefon = k.Yayinevi }))
                  .ToList();

            dataGridView1.DataSource = sonuc;
        }
        private async void simpleButton2_Click(object sender, EventArgs e)
        {

            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen silinecek bir kayıt seçiniz.");
                    return;
                }

                var optionsBuilder = new DbContextOptionsBuilder<AppDbCon>();
                optionsBuilder.UseSqlServer("Server=DESKTOP-TMC5GOI\\SQLEXPRESS;Database=Genel;Trusted_Connection=True;TrustServerCertificate=True;");
                using var context = new AppDbCon(optionsBuilder.Options);
                var kisiService = new KisiService(context);
                var kitapService = new KitapService(context);

                var selectedRow = dataGridView1.SelectedRows[0];
                int id = Convert.ToInt32(selectedRow.Cells["ID"].Value);
                string tip = selectedRow.Cells["Tip"].Value.ToString();

                if (tip == "Kişi")
                {
                    await kisiService.DeleteKisiAsync(id);
                    MessageBox.Show("Kişi başarıyla silindi!");
                }
                else if (tip == "Kitap")
                {
                    await kitapService.DeleteKitapAsync(id);
                    MessageBox.Show("Kitap başarıyla silindi!");
                }

                simpleButton1_Click(sender, e);
            }

        }
    }
}