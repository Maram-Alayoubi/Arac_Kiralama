namespace AracKiralama
{
    partial class RaporForm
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
            this.txtArama = new System.Windows.Forms.TextBox();
            this.cmbTurFiltre = new System.Windows.Forms.ComboBox();
            this.cmbSirala = new System.Windows.Forms.ComboBox();
            this.btnFiltrele = new System.Windows.Forms.Button();
            this.txtPlakaHizli = new System.Windows.Forms.TextBox();
            this.btnPlakaBul = new System.Windows.Forms.Button();
            this.lstAraclar = new System.Windows.Forms.ListBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnRaporOlustur = new System.Windows.Forms.Button();
            this.rtbRapor = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtArama
            // 
            this.txtArama.Location = new System.Drawing.Point(254, 72);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(231, 24);
            this.txtArama.TabIndex = 0;
           // this.txtArama.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // cmbTurFiltre
            // 
            this.cmbTurFiltre.FormattingEnabled = true;
            this.cmbTurFiltre.Location = new System.Drawing.Point(254, 118);
            this.cmbTurFiltre.Name = "cmbTurFiltre";
            this.cmbTurFiltre.Size = new System.Drawing.Size(231, 24);
            this.cmbTurFiltre.TabIndex = 1;
            // 
            // cmbSirala
            // 
            this.cmbSirala.FormattingEnabled = true;
            this.cmbSirala.Location = new System.Drawing.Point(254, 161);
            this.cmbSirala.Name = "cmbSirala";
            this.cmbSirala.Size = new System.Drawing.Size(231, 24);
            this.cmbSirala.TabIndex = 2;
            // 
            // btnFiltrele
            // 
            this.btnFiltrele.BackColor = System.Drawing.Color.GhostWhite;
            this.btnFiltrele.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnFiltrele.Location = new System.Drawing.Point(254, 210);
            this.btnFiltrele.Name = "btnFiltrele";
            this.btnFiltrele.Size = new System.Drawing.Size(102, 50);
            this.btnFiltrele.TabIndex = 3;
            this.btnFiltrele.Text = "Filtrele / Ara";
            this.btnFiltrele.UseVisualStyleBackColor = false;
            this.btnFiltrele.Click += new System.EventHandler(this.btnFiltrele_Click);
            // 
            // txtPlakaHizli
            // 
            this.txtPlakaHizli.Location = new System.Drawing.Point(254, 327);
            this.txtPlakaHizli.Name = "txtPlakaHizli";
            this.txtPlakaHizli.Size = new System.Drawing.Size(231, 24);
            this.txtPlakaHizli.TabIndex = 4;
            // 
            // btnPlakaBul
            // 
            this.btnPlakaBul.BackColor = System.Drawing.Color.White;
            this.btnPlakaBul.Location = new System.Drawing.Point(254, 374);
            this.btnPlakaBul.Name = "btnPlakaBul";
            this.btnPlakaBul.Size = new System.Drawing.Size(102, 50);
            this.btnPlakaBul.TabIndex = 5;
            this.btnPlakaBul.Text = "Plakayla Bul";
            this.btnPlakaBul.UseVisualStyleBackColor = false;
            this.btnPlakaBul.Click += new System.EventHandler(this.btnPlakaBul_Click);
            // 
            // lstAraclar
            // 
            this.lstAraclar.FormattingEnabled = true;
            this.lstAraclar.ItemHeight = 16;
            this.lstAraclar.Location = new System.Drawing.Point(653, 84);
            this.lstAraclar.Name = "lstAraclar";
            this.lstAraclar.Size = new System.Drawing.Size(298, 132);
            this.lstAraclar.TabIndex = 6;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // btnRaporOlustur
            // 
            this.btnRaporOlustur.Location = new System.Drawing.Point(653, 233);
            this.btnRaporOlustur.Name = "btnRaporOlustur";
            this.btnRaporOlustur.Size = new System.Drawing.Size(147, 50);
            this.btnRaporOlustur.TabIndex = 8;
            this.btnRaporOlustur.Text = "LINQ Raporlarını Getir";
            this.btnRaporOlustur.UseVisualStyleBackColor = true;
            this.btnRaporOlustur.Click += new System.EventHandler(this.btnRaporOlustur_Click);
            // 
            // rtbRapor
            // 
            this.rtbRapor.Location = new System.Drawing.Point(653, 327);
            this.rtbRapor.Name = "rtbRapor";
            this.rtbRapor.Size = new System.Drawing.Size(298, 132);
            this.rtbRapor.TabIndex = 9;
            this.rtbRapor.Text = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(31, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(189, 17);
            this.label1.TabIndex = 11;
            this.label1.Text = "Arama (Plaka / Marka / Model)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(152, 121);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 17);
            this.label2.TabIndex = 12;
            this.label2.Text = "Araç Türü";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(162, 168);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 17);
            this.label3.TabIndex = 13;
            this.label3.Text = "Sıralama";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label4.Location = new System.Drawing.Point(156, 327);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 17);
            this.label4.TabIndex = 14;
            this.label4.Text = "Hızlı Plaka";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label5.Location = new System.Drawing.Point(634, 54);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(74, 17);
            this.label5.TabIndex = 15;
            this.label5.Text = "Araç Listesi";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label6.Location = new System.Drawing.Point(634, 295);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(123, 17);
            this.label6.TabIndex = 16;
            this.label6.Text = "Raporlar ve Olaylar";
            // 
            // RaporForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(1100, 742);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.rtbRapor);
            this.Controls.Add(this.btnRaporOlustur);
            this.Controls.Add(this.lstAraclar);
            this.Controls.Add(this.btnPlakaBul);
            this.Controls.Add(this.txtPlakaHizli);
            this.Controls.Add(this.btnFiltrele);
            this.Controls.Add(this.cmbSirala);
            this.Controls.Add(this.cmbTurFiltre);
            this.Controls.Add(this.txtArama);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "RaporForm";
            this.Text = "RaporForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.ComboBox cmbTurFiltre;
        private System.Windows.Forms.ComboBox cmbSirala;
        private System.Windows.Forms.Button btnFiltrele;
        private System.Windows.Forms.TextBox txtPlakaHizli;
        private System.Windows.Forms.Button btnPlakaBul;
        private System.Windows.Forms.ListBox lstAraclar;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Button btnRaporOlustur;
        private System.Windows.Forms.RichTextBox rtbRapor;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}