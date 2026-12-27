using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace F1Start
{
    public partial class FormIstatistik : Form
    {
        public int KullaniciId;
        private DBManagement db = new DBManagement("f1start.db");


        public FormIstatistik()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        private void GrafikDoldur()
        {
            List<Deneme> liste = db.DenemeleriGetir(KullaniciId);
            if (liste.Count==0)
            {
                lblOrtalama.Text = "Henüz deneme yok";
                lblEnIyi.Text = "En iyi: -";
                lblDenemeSayisi.Text = "Deneme sayısı: 0";
                return;
            }

            chartTepki.Series.Clear();
            Series seri = chartTepki.Series.Add("Tepki(ms)");
            seri.ChartType = SeriesChartType.Line;
            seri.MarkerStyle = MarkerStyle.Circle;
            int sira = 1; //grafikte kacıncı x
            int toplam = 0;//tepki süresi toplamı
            int enIyi = int.MaxValue;

            foreach(Deneme d in liste)
            {
                int ms = d.TepkiMs.Value;
                seri.Points.AddXY(sira, ms);

                toplam += ms;
                if(enIyi>ms)
                {
                    enIyi = ms;
                }
                sira++;


            }

            int ortalama = toplam / liste.Count;

            lblOrtalama.Text = $"Ortalama Tepki Süresi: {ortalama.ToString()} ms";
            lblEnIyi.Text = $"En İyi Tepki Süresi: {enIyi.ToString()} ms";
            lblDenemeSayisi.Text = $"Deneme sayısı: {liste.Count}";

        }

        private void FormIstatistik_Load(object sender, EventArgs e)
        {
            MinimumSize = Size;
            GrafikDoldur();
            cmbSeviye.Items.Add("Seviye 1");
            cmbSeviye.Items.Add("Seviye 2");
            cmbSeviye.SelectedIndex = 0;

        }

        private void cmbSeviye_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvSkorlar.DataSource = db.EnIyiSkorlar(cmbSeviye.SelectedIndex + 1);
            foreach (DataGridViewColumn sutun in dgvSkorlar.Columns)
                sutun.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
