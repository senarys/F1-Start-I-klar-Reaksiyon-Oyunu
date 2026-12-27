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
    public partial class FormGiris : Form
    {
        private DBManagement db = new DBManagement("f1start.db");

        public FormGiris()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MinimumSize = Size;

        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtKullaniciAdi.Text))
            {
                MessageBox.Show("Kullanıcı adı boş bırakılamaz.");
                return;
            }
            if(string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Şİfre boş bırakılamaz.");
                return;
            }

            int kullaniciId = db.GirisKontrol(txtKullaniciAdi.Text, txtSifre.Text);

            if(kullaniciId==-1)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.");
                return;
            }
            else
            {
                FormAnaMenu frmAnaMenu = new FormAnaMenu();
                frmAnaMenu.kullaniciId = kullaniciId;
                frmAnaMenu.kullaniciAdi = txtKullaniciAdi.Text;

                this.Hide();
                frmAnaMenu.ShowDialog();

                txtSifre.Clear();
                this.Show();


            }
        }

        private void btn_Kayit_Click(object sender, EventArgs e)
        {
            FormKayit frmKayit = new FormKayit();
            frmKayit.ShowDialog();
        }
    }
}
