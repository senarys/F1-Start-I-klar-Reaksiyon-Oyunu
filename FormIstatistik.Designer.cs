namespace F1Start
{
    partial class FormIstatistik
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chartTepki = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblOrtalama = new System.Windows.Forms.Label();
            this.lblEnIyi = new System.Windows.Forms.Label();
            this.lblDenemeSayisi = new System.Windows.Forms.Label();
            this.cmbSeviye = new System.Windows.Forms.ComboBox();
            this.dgvSkorlar = new System.Windows.Forms.DataGridView();
            this.btnGeri = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chartTepki)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkorlar)).BeginInit();
            this.SuspendLayout();
            // 
            // chartTepki
            // 
            chartArea4.Name = "ChartArea1";
            this.chartTepki.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this.chartTepki.Legends.Add(legend4);
            this.chartTepki.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.chartTepki.Location = new System.Drawing.Point(11, 12);
            this.chartTepki.Name = "chartTepki";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            this.chartTepki.Series.Add(series4);
            this.chartTepki.Size = new System.Drawing.Size(860, 320);
            this.chartTepki.TabIndex = 0;
            this.chartTepki.Text = "chart1";
            // 
            // lblOrtalama
            // 
            this.lblOrtalama.AutoSize = false;
            this.lblOrtalama.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.lblOrtalama.Location = new System.Drawing.Point(12, 342);
            this.lblOrtalama.Name = "lblOrtalama";
            this.lblOrtalama.Size = new System.Drawing.Size(286, 30);
            this.lblOrtalama.TabIndex = 1;
            this.lblOrtalama.Text = "Denemeler";
            this.lblOrtalama.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEnIyi
            // 
            this.lblEnIyi.AutoSize = false;
            this.lblEnIyi.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.lblEnIyi.Location = new System.Drawing.Point(298, 342);
            this.lblEnIyi.Name = "lblEnIyi";
            this.lblEnIyi.Size = new System.Drawing.Size(286, 30);
            this.lblEnIyi.TabIndex = 2;
            this.lblEnIyi.Text = "En İyi";
            this.lblEnIyi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDenemeSayisi
            // 
            this.lblDenemeSayisi.AutoSize = false;
            this.lblDenemeSayisi.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.lblDenemeSayisi.Location = new System.Drawing.Point(584, 342);
            this.lblDenemeSayisi.Name = "lblDenemeSayisi";
            this.lblDenemeSayisi.Size = new System.Drawing.Size(286, 30);
            this.lblDenemeSayisi.TabIndex = 3;
            this.lblDenemeSayisi.Text = "Deneme Sayısı";
            this.lblDenemeSayisi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cmbSeviye
            // 
            this.cmbSeviye.FormattingEnabled = true;
            this.cmbSeviye.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.cmbSeviye.Location = new System.Drawing.Point(366, 380);
            this.cmbSeviye.Name = "cmbSeviye";
            this.cmbSeviye.Size = new System.Drawing.Size(150, 24);
            this.cmbSeviye.TabIndex = 4;
            this.cmbSeviye.SelectedIndexChanged += new System.EventHandler(this.cmbSeviye_SelectedIndexChanged);
            // 
            // dgvSkorlar
            // 
            this.dgvSkorlar.AllowUserToAddRows = false;
            this.dgvSkorlar.AllowUserToDeleteRows = false;
            this.dgvSkorlar.AllowUserToOrderColumns = true;
            this.dgvSkorlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSkorlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSkorlar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSkorlar.Location = new System.Drawing.Point(11, 420);
            this.dgvSkorlar.Name = "dgvSkorlar";
            this.dgvSkorlar.ReadOnly = true;
            this.dgvSkorlar.RowHeadersWidth = 51;
            this.dgvSkorlar.RowTemplate.Height = 24;
            this.dgvSkorlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSkorlar.Size = new System.Drawing.Size(860, 230);
            this.dgvSkorlar.TabIndex = 5;
            // 
            // btnGeri
            // 
            this.btnGeri.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnGeri.Location = new System.Drawing.Point(11, 660);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(100, 40);
            this.btnGeri.TabIndex = 6;
            this.btnGeri.Text = "Geri";
            this.btnGeri.UseVisualStyleBackColor = true;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // FormIstatistik
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnGeri;
            this.Controls.Add(this.btnGeri);
            this.ClientSize = new System.Drawing.Size(882, 710);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.Controls.Add(this.dgvSkorlar);
            this.Controls.Add(this.cmbSeviye);
            this.Controls.Add(this.lblDenemeSayisi);
            this.Controls.Add(this.lblEnIyi);
            this.Controls.Add(this.lblOrtalama);
            this.Controls.Add(this.chartTepki);
            this.Name = "FormIstatistik";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "F1 Start - İstatistik";
            this.Load += new System.EventHandler(this.FormIstatistik_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartTepki)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkorlar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartTepki;
        private System.Windows.Forms.Label lblOrtalama;
        private System.Windows.Forms.Label lblEnIyi;
        private System.Windows.Forms.Label lblDenemeSayisi;
        private System.Windows.Forms.ComboBox cmbSeviye;
        private System.Windows.Forms.DataGridView dgvSkorlar;
        private System.Windows.Forms.Button btnGeri;
    }
}