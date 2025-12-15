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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace UI
{
    public partial class XtraForm1 : DevExpress.XtraEditors.XtraForm
    {

        public XtraForm1()
        {
            InitializeComponent();
            using (var context = new AppDbCon(new DbContextOptionsBuilder<AppDbCon>()
    .UseSqlServer("Server=DESKTOP-TMC5GOI\\SQLEXPRESS;Database=Genel;Trusted_Connection=True;TrustServerCertificate=True;")
    .Options)) ;
        }

        private void XtraForm1_Load(object sender, EventArgs e)
        {

        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {

        }

        private void textEdit2_EditValueChanged(object sender, EventArgs e)
        {


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void simpleButton1_Click_1(object sender, EventArgs e)
        {

        }

        private void simpleButton1_Click_2(object sender, EventArgs e)
        {

         
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void simpleButton1_Click_3(object sender, EventArgs e)
        {
            {

                {
                    string kullaniciAdi = textBox1.Text.Trim();

                    if (string.IsNullOrEmpty(kullaniciAdi))
                    {
                        MessageBox.Show("Lütfen kullanıcı adınızı giriniz!");
                        return;
                    }

                    using (var context = new AppDbCon())
                    {
                        var kisi = context.Kisiler.FirstOrDefault(k => k.Ad == kullaniciAdi);

                        if (kisi == null)
                        {
                            MessageBox.Show("Böyle bir kullanıcı bulunamadı!");
                            return;
                        }

                        if (kisi.Rol == RolTuru.PERSONEL)
                        {
                            XtraForm2 frm2 = new XtraForm2(kisi.KisiID);
                            frm2.Show();
                            this.Hide();
                        }
                        else if (kisi.Rol == RolTuru.KULLANICI)
                        {
                            XtraForm3 frm3 = new XtraForm3(kisi.KisiID);
                            frm3.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Rol tanımsız!");
                        }
                    }
                }
            }
        }
    }
}
        

