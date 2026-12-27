using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace F1Start
{
    public partial class FormKayit : Form
    {
        private DBManagement db = new DBManagement("f1start.db");
        public FormKayit()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        private void FormKayit_Load(object sender, EventArgs e)
        {
            MinimumSize = Size;
        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtKullaniciAdi.Text))
            {
                MessageBox.Show("Kullanıcı adı boş bırakılamaz.");
                return;
            }
            if(string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Şifre boş bırakılamaz.");
                return;
            }

            bool basarili = db.KullaniciEkle(txtKullaniciAdi.Text, txtSifre.Text);
            if(basarili==true)
            {
                MessageBox.Show("Kayıt başarılı.");
                this.Close();
            }
            else
            {
                MessageBox.Show("Bu kullanıcı adı zaten mevcut.");
                this.Close();
            }

        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
