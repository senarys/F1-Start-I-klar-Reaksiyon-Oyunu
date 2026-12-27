namespace F1Start
{
    partial class FormOyun
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlIsik1 = new System.Windows.Forms.Panel();
            this.pnlIsik2 = new System.Windows.Forms.Panel();
            this.pnlIsik3 = new System.Windows.Forms.Panel();
            this.pnlIsik4 = new System.Windows.Forms.Panel();
            this.pnlIsik5 = new System.Windows.Forms.Panel();
            this.btnBaslat = new System.Windows.Forms.Button();
            this.lblDurum = new System.Windows.Forms.Label();
            this.lblSonuc = new System.Windows.Forms.Label();
            this.btnGeri = new System.Windows.Forms.Button();
            this.tmrIsik = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // pnlIsik1
            // 
            this.pnlIsik1.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.pnlIsik1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlIsik1.Location = new System.Drawing.Point(104, 174);
            this.pnlIsik1.Name = "pnlIsik1";
            this.pnlIsik1.Size = new System.Drawing.Size(100, 100);
            this.pnlIsik1.TabIndex = 0;
            // 
            // pnlIsik2
            // 
            this.pnlIsik2.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.pnlIsik2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlIsik2.Location = new System.Drawing.Point(227, 174);
            this.pnlIsik2.Name = "pnlIsik2";
            this.pnlIsik2.Size = new System.Drawing.Size(100, 100);
            this.pnlIsik2.TabIndex = 1;
            // 
            // pnlIsik3
            // 
            this.pnlIsik3.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.pnlIsik3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlIsik3.Location = new System.Drawing.Point(350, 174);
            this.pnlIsik3.Name = "pnlIsik3";
            this.pnlIsik3.Size = new System.Drawing.Size(100, 100);
            this.pnlIsik3.TabIndex = 2;
            // 
            // pnlIsik4
            // 
            this.pnlIsik4.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.pnlIsik4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlIsik4.Location = new System.Drawing.Point(473, 174);
            this.pnlIsik4.Name = "pnlIsik4";
            this.pnlIsik4.Size = new System.Drawing.Size(100, 100);
            this.pnlIsik4.TabIndex = 3;
            // 
            // pnlIsik5
            // 
            this.pnlIsik5.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.pnlIsik5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlIsik5.Location = new System.Drawing.Point(596, 174);
            this.pnlIsik5.Name = "pnlIsik5";
            this.pnlIsik5.Size = new System.Drawing.Size(100, 100);
            this.pnlIsik5.TabIndex = 4;
            // 
            // btnBaslat
            // 
            this.btnBaslat.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnBaslat.Location = new System.Drawing.Point(300, 320);
            this.btnBaslat.Name = "btnBaslat";
            this.btnBaslat.Size = new System.Drawing.Size(200, 50);
            this.btnBaslat.TabIndex = 5;
            this.btnBaslat.Text = "BAŞLAT";
            this.btnBaslat.UseVisualStyleBackColor = true;
            this.btnBaslat.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnBaslat_MouseDown);
            // 
            // lblDurum
            // 
            this.lblDurum.BackColor = System.Drawing.Color.Crimson;
            this.lblDurum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDurum.Location = new System.Drawing.Point(0, 35);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(800, 50);
            this.lblDurum.TabIndex = 6;
            this.lblDurum.Text = "Başlamak için Starta bas!";
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSonuc
            // 
            this.lblSonuc.BackColor = System.Drawing.Color.White;
            this.lblSonuc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSonuc.Location = new System.Drawing.Point(0, 95);
            this.lblSonuc.Name = "lblSonuc";
            this.lblSonuc.Size = new System.Drawing.Size(800, 55);
            this.lblSonuc.TabIndex = 7;
            this.lblSonuc.Text = "Sonuçlar burada görünecek.";
            this.lblSonuc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnGeri
            // 
            this.btnGeri.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnGeri.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnGeri.Location = new System.Drawing.Point(12, 398);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(100, 40);
            this.btnGeri.TabIndex = 8;
            this.btnGeri.TabStop = false;
            this.btnGeri.Text = "Geri";
            this.btnGeri.UseVisualStyleBackColor = true;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            this.btnGeri.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnGeri_MouseUp);
            // 
            // tmrIsik
            // 
            this.tmrIsik.Tick += new System.EventHandler(this.tmrIsik_Tick);
            // 
            // FormOyun
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.WindowText;
            this.CancelButton = this.btnGeri;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnGeri);
            this.Controls.Add(this.lblSonuc);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.btnBaslat);
            this.Controls.Add(this.pnlIsik5);
            this.Controls.Add(this.pnlIsik4);
            this.Controls.Add(this.pnlIsik3);
            this.Controls.Add(this.pnlIsik2);
            this.Controls.Add(this.pnlIsik1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.KeyPreview = true;
            this.MaximizeBox = true;
            this.Name = "FormOyun";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Start Işıkları";
            this.Load += new System.EventHandler(this.FormOyun_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormOyun_KeyDown);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlIsik1;
        private System.Windows.Forms.Panel pnlIsik2;
        private System.Windows.Forms.Panel pnlIsik3;
        private System.Windows.Forms.Panel pnlIsik4;
        private System.Windows.Forms.Panel pnlIsik5;
        private System.Windows.Forms.Button btnBaslat;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label lblSonuc;
        private System.Windows.Forms.Timer tmrIsik;
        private System.Windows.Forms.Button btnGeri;
    }
}