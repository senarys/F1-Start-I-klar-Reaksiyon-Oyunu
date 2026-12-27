using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;


namespace F1Start
{
    public partial class FormAnaMenu : Form
    {
        public DBManagement db = new DBManagement("f1start.db");
        public int kullaniciId;
        public string kullaniciAdi;

        public FormAnaMenu()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        private void FormAnaMenu_Load(object sender, EventArgs e)
        {
            MinimumSize = Size;
            lblHosgeldin.Text = "Hoşgeldin" +" "+kullaniciAdi+",";
        }

        private void oturumuKapatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void seviye1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormOyun frmOyun = new FormOyun();
            frmOyun.KullaniciId = kullaniciId;
            frmOyun.Seviye = 1;
            frmOyun.OyunBitti += OyunBittiginde;
            frmOyun.ShowDialog();
        }

        private void seviye2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormOyun frmOyun = new FormOyun();
            frmOyun.KullaniciId = kullaniciId;
            frmOyun.Seviye = 2;
            frmOyun.OyunBitti += OyunBittiginde;
            frmOyun.ShowDialog();
        }

        private void istatistikToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormIstatistik frmIstatistik = new FormIstatistik();
            frmIstatistik.KullaniciId = kullaniciId;
            frmIstatistik.ShowDialog();
        }

        private void sonuçlarıDışaAktarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV dosyası|*.csv";
            sfd.FileName = kullaniciAdi + "_sonuclar.csv";

            if (sfd.ShowDialog() != DialogResult.OK)
                return;                                   

            DataTable oyunlar = db.OyunlariGetir(kullaniciId);
            if (oyunlar.Rows.Count == 0)
            {
                MessageBox.Show("Henüz oynanmış oyun yok.");
                return;
            }

            using (StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
            {
                sw.WriteLine("Tarih;Seviye;Puan");        
                foreach (DataRow satir in oyunlar.Rows)
                    sw.WriteLine($"{satir["Tarih"]};{satir["Seviye"]};{satir["Puan"]}");
            }

            MessageBox.Show("Sonuçlar kaydedildi.");
        }

        private void OyunBittiginde(object sender, int puan)
        {
            lblSonSkor.Text = $"Son skor: {puan}";
        }
    }
}
