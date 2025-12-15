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
using Entities;

namespace UI
{
    public partial class XtraForm2 : DevExpress.XtraEditors.XtraForm
    {
        public XtraForm2(int kisiID)
        {
            InitializeComponent();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void labelControl1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
             

        }

        private async void XtraForm2_Load(object sender, EventArgs e)
        {
            {
            
                var optionsBuilder = new DbContextOptionsBuilder<AppDbCon>();
                optionsBuilder.UseSqlServer("Server=DESKTOP-TMC5GOI\\SQLEXPRESS;Database=Genel;Trusted_Connection=True;TrustServerCertificate=True;");

                using var context = new AppDbCon(optionsBuilder.Options);
                var kisiService = new KisiService(context);
                var kitapService = new KitapService(context);

                var kisiler = await kisiService.GetAllKisilerAsync();
                var kitaplar = await kitapService.GetAllKitaplarAsync();

                var personel = kisiler.Where(k => k.Rol == RolTuru.PERSONEL).ToList();
                var kullanıcı = kisiler.Where(k => k.Rol == RolTuru.KULLANICI).ToList();

                         
                dataGridView2.DataSource = personel;
                dataGridView3.DataSource = kullanıcı;
                dataGridView1.DataSource = kitaplar;
            }
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            XtraForm4 form4 = new XtraForm4();
            form4.Show();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            XtraForm5 form5 = new XtraForm5();
            form5.Show();
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            XtraForm6 form6 = new XtraForm6();
            form6.Show();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
             
                dataGridView1.Columns["ÖdüncKitaplar"].Visible = false;

        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}