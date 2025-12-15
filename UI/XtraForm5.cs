using Business;
using DataAccess;
using DevExpress.XtraEditors;
using Entities;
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
    public partial class XtraForm5 : DevExpress.XtraEditors.XtraForm
    {
        public XtraForm5()
        {
            InitializeComponent();
        }

        private void XtraForm5_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = Enum.GetValues(typeof(RolTuru));

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            var rol = (RolTuru)comboBox1.SelectedItem;

            var kisi = new KisiTablo
            {
                Ad = textBox1.Text,
                Soyad = textBox2.Text,
                Tc = textBox3.Text,
                Telefon = textBox4.Text,
                Rol = rol
            };

            var optionsBuilder = new DbContextOptionsBuilder<AppDbCon>();
            optionsBuilder.UseSqlServer("Server=DESKTOP-TMC5GOI\\SQLEXPRESS;Database=Genel;Trusted_Connection=True;TrustServerCertificate=True;");

            using var context = new AppDbCon(optionsBuilder.Options);
            var kisiService = new KisiService(context);

            await kisiService.AddKisiAsync(kisi);

            MessageBox.Show("Kayıt başarılı!");

            ClearTextBoxes();
        }

        private void ClearTextBoxes()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // tuşu engelle
            }
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // tuşu engelle
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
