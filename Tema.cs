using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace F1Start
{
    // Uygulamanın renk ve fontları tek yerde. Panel'lere (start ışıkları) dokunulmaz.
    internal static class Tema
    {
        private static readonly Color ArkaPlan = Color.FromArgb(21, 21, 30);
        private static readonly Color KutuZemini = Color.FromArgb(40, 40, 52);
        private static readonly Color Cizgi = Color.FromArgb(70, 70, 88);
        private static readonly Color Vurgu = Color.FromArgb(225, 6, 0);
        private static readonly Color Yazi = Color.White;

        // Koleksiyonlar yaşadığı sürece fontlar geçerli kalır, bu yüzden static alanda tutuluyor.
        // Aynı koleksiyona yüklenirse GDI+ gerçek Bold dosyasını kullanmıyor, o yüzden ikisi ayrı.
        private static readonly PrivateFontCollection NormalKoleksiyon = new PrivateFontCollection();
        private static readonly PrivateFontCollection KalinKoleksiyon = new PrivateFontCollection();
        private static readonly FontFamily TitilliumNormal = FontYukle(NormalKoleksiyon, "TitilliumWeb-Regular.ttf");
        private static readonly FontFamily TitilliumKalin = FontYukle(KalinKoleksiyon, "TitilliumWeb-Bold.ttf");

        private static readonly Font NormalFont = FontOlustur(11F, FontStyle.Regular);
        private static readonly Font KalinFont = FontOlustur(11F, FontStyle.Bold);
        private static readonly Font BaslikFont = FontOlustur(24F, FontStyle.Bold);
        private static readonly Font HosgeldinFont = FontOlustur(22F, FontStyle.Bold);
        private static readonly Font DurumFont = FontOlustur(20F, FontStyle.Bold);
        private static readonly Font GrafikFont = FontOlustur(8F, FontStyle.Regular);

        private static FontFamily FontYukle(PrivateFontCollection koleksiyon, string dosya)
        {
            try
            {
                koleksiyon.AddFontFile(Path.Combine(Application.StartupPath, "Fonts", dosya));

                return koleksiyon.Families.Length > 0 ? koleksiyon.Families[0] : null;
            }
            catch (Exception)
            {
                // Dosya yok ya da bozuk: program Segoe UI ile devam eder.
                return null;
            }
        }

        private static Font FontOlustur(float boyut, FontStyle stil)
        {
            FontFamily aile = stil == FontStyle.Bold ? TitilliumKalin : TitilliumNormal;
            if (aile != null)
            {
                try
                {
                    return new Font(aile, boyut, stil);
                }
                catch (ArgumentException)
                {
                    // Aşağıdaki Segoe UI kullanılır.
                }
            }

            return new Font("Segoe UI", boyut, stil);
        }

        // Label'lar dosyadan yüklenen fontu GDI+ ile çiziyor.
        private static bool OzelFontMu(Font font)
        {
            return font.FontFamily.Name != "Segoe UI";
        }

        public static void Uygula(Form form)
        {
            // Formun fontu bilerek değiştirilmiyor: AutoScaleMode.Font yerleşimi yeniden ölçekler.
            form.BackColor = ArkaPlan;
            form.ForeColor = Yazi;

            KontrolleriBoya(form.Controls);
        }

        private static void KontrolleriBoya(Control.ControlCollection kontroller)
        {
            foreach (Control kontrol in kontroller)
            {
                if (kontrol is Button buton)
                {
                    ButonBoya(buton);
                }
                else if (kontrol is Label etiket)
                {
                    EtiketBoya(etiket);
                }
                else if (kontrol is TextBox kutu)
                {
                    kutu.BackColor = KutuZemini;
                    kutu.ForeColor = Yazi;
                    kutu.BorderStyle = BorderStyle.FixedSingle;
                    kutu.Font = NormalFont;
                }
                else if (kontrol is ComboBox liste)
                {
                    liste.BackColor = KutuZemini;
                    liste.ForeColor = Yazi;
                    liste.FlatStyle = FlatStyle.Flat;
                    liste.Font = NormalFont;
                }
                else if (kontrol is DataGridView tablo)
                {
                    TabloBoya(tablo);
                }
                else if (kontrol is MenuStrip menu)
                {
                    MenuBoya(menu);
                }
                else if (kontrol is Chart grafik)
                {
                    GrafikBoya(grafik);
                }
                else if (kontrol.HasChildren)
                {
                    KontrolleriBoya(kontrol.Controls);
                }
            }
        }

        private static void ButonBoya(Button buton)
        {
            buton.FlatStyle = FlatStyle.Flat;
            buton.FlatAppearance.BorderSize = 0;
            buton.BackColor = Vurgu;
            buton.ForeColor = Yazi;
            buton.Font = KalinFont;
            // GDI+ bu boyutta "i" harfinin noktasını gövdeye yapıştırıyor, butonlar GDI ile çiziliyor.
            buton.UseCompatibleTextRendering = false;
        }

        private static void EtiketBoya(Label etiket)
        {
            etiket.BackColor = Color.Transparent;
            etiket.ForeColor = Yazi;

            switch (etiket.Name)
            {
                case "lblBaslik":
                case "lblKayit":
                case "lblSonuc":
                    etiket.Font = BaslikFont;
                    break;
                case "lblHosgeldin":
                    etiket.Font = HosgeldinFont;
                    break;
                case "lblDurum":
                    etiket.Font = DurumFont;
                    break;
                default:
                    etiket.Font = NormalFont;
                    break;
            }

            etiket.UseCompatibleTextRendering = OzelFontMu(etiket.Font);
        }

        private static void TabloBoya(DataGridView tablo)
        {
            tablo.Font = NormalFont;
            tablo.BackgroundColor = ArkaPlan;
            tablo.GridColor = Cizgi;
            tablo.BorderStyle = BorderStyle.None;

            tablo.DefaultCellStyle.BackColor = KutuZemini;
            tablo.DefaultCellStyle.ForeColor = Yazi;
            tablo.DefaultCellStyle.SelectionBackColor = Cizgi;
            tablo.DefaultCellStyle.SelectionForeColor = Yazi;

            // Kapatılmazsa Windows teması başlık renklerini ezer.
            tablo.EnableHeadersVisualStyles = false;
            tablo.ColumnHeadersDefaultCellStyle.BackColor = Vurgu;
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Yazi;
            tablo.ColumnHeadersDefaultCellStyle.SelectionBackColor = Vurgu;
            tablo.ColumnHeadersDefaultCellStyle.Font = KalinFont;

            tablo.RowHeadersDefaultCellStyle.BackColor = KutuZemini;
            tablo.RowHeadersDefaultCellStyle.ForeColor = Yazi;
            tablo.RowHeadersDefaultCellStyle.SelectionBackColor = Cizgi;
        }

        private static void GrafikBoya(Chart grafik)
        {
            grafik.BackColor = ArkaPlan;

            // Seriler sonradan kodla eklendiği için renk seriye değil palete veriliyor.
            grafik.Palette = ChartColorPalette.None;
            grafik.PaletteCustomColors = new[] { Vurgu };

            foreach (ChartArea alan in grafik.ChartAreas)
            {
                alan.BackColor = ArkaPlan;
                foreach (Axis eksen in alan.Axes)
                {
                    eksen.LabelStyle.ForeColor = Yazi;
                    eksen.TitleForeColor = Yazi;
                    eksen.LabelStyle.Font = GrafikFont;
                    eksen.TitleFont = GrafikFont;
                    eksen.LineColor = Yazi;
                    eksen.MajorTickMark.LineColor = Yazi;
                    eksen.MajorGrid.LineColor = Cizgi;
                }
            }

            foreach (Legend aciklama in grafik.Legends)
            {
                aciklama.BackColor = ArkaPlan;
                aciklama.ForeColor = Yazi;
                aciklama.Font = GrafikFont;
            }
        }

        private static void MenuBoya(MenuStrip menu)
        {
            menu.Renderer = new MenuCizici();
            menu.BackColor = KutuZemini;
            menu.ForeColor = Yazi;
            menu.Font = NormalFont;

            MenuOgeleriniBoya(menu.Items);
        }

        private static void MenuOgeleriniBoya(ToolStripItemCollection ogeler)
        {
            foreach (ToolStripItem oge in ogeler)
            {
                oge.ForeColor = Yazi;
                oge.Font = NormalFont;

                if (oge is ToolStripMenuItem menuOgesi && menuOgesi.HasDropDownItems)
                {
                    MenuOgeleriniBoya(menuOgesi.DropDownItems);
                }
            }
        }

        private class MenuCizici : ToolStripProfessionalRenderer
        {
            public MenuCizici() : base(new MenuRenkleri())
            {
            }

            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
            {
                e.ArrowColor = Yazi;
                base.OnRenderArrow(e);
            }
        }

        private class MenuRenkleri : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin { get { return KutuZemini; } }
            public override Color MenuStripGradientEnd { get { return KutuZemini; } }
            public override Color ToolStripDropDownBackground { get { return KutuZemini; } }
            public override Color ImageMarginGradientBegin { get { return KutuZemini; } }
            public override Color ImageMarginGradientMiddle { get { return KutuZemini; } }
            public override Color ImageMarginGradientEnd { get { return KutuZemini; } }
            public override Color MenuBorder { get { return Cizgi; } }
            public override Color MenuItemBorder { get { return Vurgu; } }
            public override Color MenuItemSelected { get { return Vurgu; } }
            public override Color MenuItemSelectedGradientBegin { get { return Vurgu; } }
            public override Color MenuItemSelectedGradientEnd { get { return Vurgu; } }
            public override Color MenuItemPressedGradientBegin { get { return Vurgu; } }
            public override Color MenuItemPressedGradientMiddle { get { return Vurgu; } }
            public override Color MenuItemPressedGradientEnd { get { return Vurgu; } }
        }
    }
}
