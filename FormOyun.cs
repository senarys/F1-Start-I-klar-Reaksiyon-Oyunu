using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace F1Start
{
    enum OyunDurumu
    {
        Hazir,
        IsiklarYakilacak,
        Bekleme,
        Sondu,
        Sonuc,
        Bitti, 
        Iptal
    }


    public partial class FormOyun : Form
    {
        public event EventHandler<int> OyunBitti;
        private DBManagement db = new DBManagement("f1start.db");
        private List<Deneme> denemeler = new List<Deneme>();
        private int toplamPuan=0;
        private Panel[] isiklar;
        private OyunDurumu durum = OyunDurumu.Hazir;
        private int yananIsik = 0;

        private Random rnd = new Random();
        private Stopwatch kronometre = new Stopwatch();

        private int denemeNo = 1;

        public int KullaniciId;
        public int Seviye = 1;


        private bool titremeVar = false; //bu denemede titreme olacak mı
        private int titremeAsamasi = 0; //0 henüz olmadı 1 ışık sönük 2 bitti
        private int titremeIsik = 0; //hangi ışık titreyecek


        public bool iptalVarMi = false;
        public int iptalSayac = 0;


        public FormOyun()
        {
            InitializeComponent();
            Tema.Uygula(this);

            isiklar = new Panel[]
            {
                pnlIsik1,pnlIsik2,pnlIsik3,pnlIsik4,pnlIsik5
            };

            // Işık panellerini yuvarlak yap
            foreach (Panel p in isiklar)
            {
                using (var yol = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    yol.AddEllipse(0, 0, p.Width, p.Height);
                    p.Region = new Region(yol);
                }
            }
        }



        private void FormOyun_Load(object sender, EventArgs e)
        {
            MinimumSize = Size;

        }



        private void btnBaslat_MouseDown(object sender, MouseEventArgs e)
        {
            OyuncuBasti();
        }

        private void FormOyun_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Space)
            {
                OyuncuBasti();
            }
        }



        private void btnGeri_Click(object sender, EventArgs e)
        {
            bool denemeYok = durum == OyunDurumu.Hazir && denemeler.Count == 0;
            if (denemeYok || durum == OyunDurumu.Bitti)
            {
                this.Close();
                return;
            }

            // Soru açıkken oyun ilerlemesin ve geçen süre tepkiye eklenmesin.
            bool zamanlayiciCalisiyordu = tmrIsik.Enabled;
            bool kronometreCalisiyordu = kronometre.IsRunning;
            tmrIsik.Stop();
            kronometre.Stop();

            // Varsayılan "Hayır": refleksle basılan Space oyundan çıkarmasın.
            DialogResult cevap = MessageBox.Show(
                "Oyun yarıda kalacak ve kaydedilmeyecek. Çıkmak istiyor musun?",
                "F1 Start",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (cevap == DialogResult.Yes)
            {
                this.Close();
                return;
            }

            if (zamanlayiciCalisiyordu) tmrIsik.Start();
            if (kronometreCalisiyordu) kronometre.Start();

            // CancelButton olduğu için form kendiliğinden kapanmasın.
            this.DialogResult = DialogResult.None;
        }

        // Fareyle tıklanınca odak btnGeri'de kalmasın, yoksa Space onu tıklar.
        private void btnGeri_MouseUp(object sender, MouseEventArgs e)
        {
            this.ActiveControl = btnBaslat;
        }



        private void OyuncuBasti()
        {
            switch(durum)
            {
                case OyunDurumu.Hazir:
                    IsiklariBaslat();
                    break;

                case OyunDurumu.IsiklarYakilacak:
                case OyunDurumu.Bekleme:
                    JumpStart();
                    break;

                case OyunDurumu.Sondu:
                    TepkiyiOlc();
                    break;

                case OyunDurumu.Sonuc:
                    SonrakiDeneme();
                    break;
                case OyunDurumu.Iptal:
                    IptalBasildi();
                    break;

            }

                
        }



        private void IsiklariBaslat()
        {
            foreach(Panel p in isiklar )
            {
                p.BackColor = Color.DarkGray;
            }

            yananIsik = 0;
            lblDurum.Text = "Hazırlan!";
            tmrIsik.Interval = 1000;
            durum = OyunDurumu.IsiklarYakilacak;
            tmrIsik.Start();
            btnBaslat.Text = "Bekle...";
        }

        private void JumpStart()
        {
            tmrIsik.Stop();

            toplamPuan -= 200;
            denemeler.Add(
                new Deneme
                {
                    DenemeNo = denemeNo,
                    TepkiMs = null,
                    Sonuc = "jumpstart"
                });

            lblSonuc.Text = "JUMP START!  (-200 puan)";
            lblDurum.Text = "Devam etmek için bas.";
            btnBaslat.Text = "DEVAM";
            foreach (Panel p in isiklar)
            {
                p.BackColor = Color.DarkGray;
            }

            durum = OyunDurumu.Sonuc;

            if (denemeNo == 5) OyunuBitir();
        }

        private void TepkiyiOlc()
        {
            kronometre.Stop();
            long tepki = kronometre.ElapsedMilliseconds;


            int puan = Math.Max(0, 1000 - 2 * (int)tepki);
            toplamPuan += puan;

            denemeler.Add(
                new Deneme
                {
                    DenemeNo = denemeNo,
                    TepkiMs = (int)tepki,
                    Sonuc = "gecerli"
                });


            lblSonuc.Text = $"{tepki} ms  (+{puan} puan)";
            lblDurum.Text = "Devam etmek için bas.";
            durum = OyunDurumu.Sonuc;
            btnBaslat.Text = "DEVAM";

            if (denemeNo == 5) OyunuBitir();
        }

        private void SonrakiDeneme()
        {
            denemeNo++;
            lblDurum.Text = denemeNo + $".Deneme. {5 -denemeNo} hakkın kaldı!";
            lblSonuc.Text = "";
            btnBaslat.Text = "BAŞLAT";
            durum = OyunDurumu.Hazir;
        }

        private void OyunuBitir()
        {
            db.OyunKaydet(KullaniciId, Seviye, toplamPuan, denemeler);
            OyunBitti?.Invoke(this, toplamPuan);
            durum = OyunDurumu.Bitti;
            lblDurum.Text = $"Oyun bitti! Toplam puan: {toplamPuan}";
            btnBaslat.Text = "BİTTİ";
        }

        private void IptalBasildi()
        {
            tmrIsik.Stop();
            toplamPuan -= 300;
            denemeler.Add(new Deneme { DenemeNo = denemeNo, TepkiMs = null, Sonuc = "iptalBasildi" });
            IptalBitir("İptal edilen startta bastın!  (-300 puan)");
        }

        private void IptalBeklendi()
        {
            toplamPuan += 150;
            denemeler.Add(new Deneme { DenemeNo = denemeNo, TepkiMs = null, Sonuc = "iptalBeklendi" });
            IptalBitir("Sakin kaldın!  (+150 puan)");
        }

        private void IptalBitir(string mesaj)
        {
            foreach (Panel p in isiklar)
                p.BackColor = Color.DarkGray;
            lblSonuc.Text = mesaj;
            lblDurum.Text = "Devam etmek için bas.";
            btnBaslat.Text = "DEVAM";
            durum = OyunDurumu.Sonuc;

            if (denemeNo == 5) OyunuBitir();
        }

        private void tmrIsik_Tick(object sender, EventArgs e)
        {
            if(durum==OyunDurumu.IsiklarYakilacak)
            {
                isiklar[yananIsik].BackColor = Color.Red;
                yananIsik++;

                if (yananIsik == 5)
                {
                    durum = OyunDurumu.Bekleme;

                    if(Seviye==2)
                    {
                        iptalVarMi = rnd.Next(100) < 20;
                        titremeVar = !iptalVarMi && rnd.Next(100) < 30;
                        titremeAsamasi = 0;
                        if (titremeVar)
                            tmrIsik.Interval = rnd.Next(400, 1201);
                        else
                            tmrIsik.Interval = rnd.Next(500, 4001);
                    }
                    else
                    {
                        titremeVar = false;
                        tmrIsik.Interval = rnd.Next(1000, 3001);
                    }
                    

                }

            }

            else if(durum==OyunDurumu.Bekleme)
            {
                if (titremeVar && titremeAsamasi == 0)
                {
                    titremeIsik = rnd.Next(5);
                    isiklar[titremeIsik].BackColor = Color.DarkGray;
                    titremeAsamasi = 1;
                    tmrIsik.Interval = 120;
                    return;
                }

                
                if (titremeVar && titremeAsamasi == 1)
                {
                    isiklar[titremeIsik].BackColor = Color.Red;
                    titremeAsamasi = 2;
                    tmrIsik.Interval = rnd.Next(800, 2001);
                    return;
                }

                if (iptalVarMi)
                {
                    durum = OyunDurumu.Iptal;
                    iptalSayac = 0;
                    tmrIsik.Interval = 250;
                    foreach (Panel p in isiklar)
                        p.BackColor = Color.Yellow;
                    lblDurum.Text = "START İPTAL! BASMA!";
                    return;
                }
                tmrIsik.Stop();
                foreach (Panel p in isiklar)
                {
                    p.BackColor = Color.DarkGray;
                }
                kronometre.Restart();
                lblDurum.Text = "BAS!";
                btnBaslat.Text = "BAS!";
                durum = OyunDurumu.Sondu;
            }
            else if (durum == OyunDurumu.Iptal)
            {
                iptalSayac++;

                Color renk = (iptalSayac % 2 == 0) ? Color.Yellow : Color.DarkGray;
                foreach (Panel p in isiklar)
                    p.BackColor = renk;

                if (iptalSayac >= 8)
                {
                    tmrIsik.Stop();
                    IptalBeklendi();
                }
            }

        }
    }
}
