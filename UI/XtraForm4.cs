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
    public partial class XtraForm4 : DevExpress.XtraEditors.XtraForm
    {
        public XtraForm4()
        {
            InitializeComponent();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
        }

        private void XtraForm4_Load(object sender, EventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            int sayfaSayisi;
            int stok;

            if (!int.TryParse(textBox3.Text, out sayfaSayisi))
            {
                MessageBox.Show("Sayfa sayısı sayı olmalı!");
                return;
            }

            if (!int.TryParse(textBox5.Text, out stok))
            {
                MessageBox.Show("Stok sayısı sayı olmalı!");
                return;
            }

            var kitap = new KitapTablo
            {
                KitapAdi = textBox1.Text,
                Yazar = textBox2.Text,
                SayfaSayisi = sayfaSayisi,
                Yayinevi = textBox4.Text,
                Stok = stok
            };



            var optionsBuilder = new DbContextOptionsBuilder<AppDbCon>();
            optionsBuilder.UseSqlServer("Server=DESKTOP-TMC5GOI\\SQLEXPRESS;Database=Genel;Trusted_Connection=True;TrustServerCertificate=True;");

            using var context = new AppDbCon(optionsBuilder.Options);
            var kitapService = new KitapService(context);

            await kitapService.AddKitapAsync(kitap);
            MessageBox.Show("Kayıt başarılı!");


            ClearTextBoxes();
        }

        private void ClearTextBoxes()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // tuşu engelle
            }
        }

        private void textBox3_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox3_Validating(object sender, CancelEventArgs e)
        {
           
        }

        private void textBox5_Validating(object sender, CancelEventArgs e)
        {
            
            }
        }
    }
