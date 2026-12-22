namespace AracKiralama
{
    partial class KiralamaForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnBakim = new System.Windows.Forms.Button();
            this.cmbKm = new System.Windows.Forms.ComboBox();
            this.cmbSigorta = new System.Windows.Forms.ComboBox();
            this.cmbGun = new System.Windows.Forms.ComboBox();
            this.cmbMusteri = new System.Windows.Forms.ComboBox();
            this.cmbArac = new System.Windows.Forms.ComboBox();
            this.lblToplamÜcret = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnIadeAl = new System.Windows.Forms.Button();
            this.btnKirala = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lstKialamalar = new System.Windows.Forms.ListBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.panel1.Controls.Add(this.btnBakim);
            this.panel1.Controls.Add(this.cmbKm);
            this.panel1.Controls.Add(this.cmbSigorta);
            this.panel1.Controls.Add(this.cmbGun);
            this.panel1.Controls.Add(this.cmbMusteri);
            this.panel1.Controls.Add(this.cmbArac);
            this.panel1.Controls.Add(this.lblToplamÜcret);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.btnIadeAl);
            this.panel1.Controls.Add(this.btnKirala);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(23, 23);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(464, 510);
            this.panel1.TabIndex = 0;
            // 
            // btnBakim
            // 
            this.btnBakim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(40)))), ((int)(((byte)(217)))));
            this.btnBakim.FlatAppearance.BorderSize = 0;
            this.btnBakim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBakim.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBakim.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnBakim.Location = new System.Drawing.Point(253, 399);
            this.btnBakim.Name = "btnBakim";
            this.btnBakim.Size = new System.Drawing.Size(90, 32);
            this.btnBakim.TabIndex = 15;
            this.btnBakim.Text = "Bakımda";
            this.btnBakim.UseVisualStyleBackColor = false;
            this.btnBakim.Click += new System.EventHandler(this.btnBakim_Click);
            // 
            // cmbKm
            // 
            this.cmbKm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbKm.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbKm.FormattingEnabled = true;
            this.cmbKm.Location = new System.Drawing.Point(172, 227);
            this.cmbKm.Name = "cmbKm";
            this.cmbKm.Size = new System.Drawing.Size(225, 25);
            this.cmbKm.TabIndex = 14;
            this.cmbKm.SelectedIndexChanged += new System.EventHandler(this.cmbKm_SelectedIndexChanged);
            // 
            // cmbSigorta
            // 
            this.cmbSigorta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSigorta.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSigorta.FormattingEnabled = true;
            this.cmbSigorta.Location = new System.Drawing.Point(172, 179);
            this.cmbSigorta.Name = "cmbSigorta";
            this.cmbSigorta.Size = new System.Drawing.Size(225, 25);
            this.cmbSigorta.TabIndex = 13;
            this.cmbSigorta.SelectedIndexChanged += new System.EventHandler(this.cmbSigorta_SelectedIndexChanged);
            // 
            // cmbGun
            // 
            this.cmbGun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbGun.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbGun.FormattingEnabled = true;
            this.cmbGun.Location = new System.Drawing.Point(172, 131);
            this.cmbGun.Name = "cmbGun";
            this.cmbGun.Size = new System.Drawing.Size(225, 25);
            this.cmbGun.TabIndex = 12;
            this.cmbGun.SelectedIndexChanged += new System.EventHandler(this.cmbGun_SelectedIndexChanged);
            // 
            // cmbMusteri
            // 
            this.cmbMusteri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMusteri.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMusteri.FormattingEnabled = true;
            this.cmbMusteri.Location = new System.Drawing.Point(172, 83);
            this.cmbMusteri.Name = "cmbMusteri";
            this.cmbMusteri.Size = new System.Drawing.Size(225, 25);
            this.cmbMusteri.TabIndex = 11;
            this.cmbMusteri.SelectedIndexChanged += new System.EventHandler(this.cmbMusteri_SelectedIndexChanged);
            // 
            // cmbArac
            // 
            this.cmbArac.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbArac.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbArac.FormattingEnabled = true;
            this.cmbArac.Location = new System.Drawing.Point(172, 35);
            this.cmbArac.Name = "cmbArac";
            this.cmbArac.Size = new System.Drawing.Size(225, 25);
            this.cmbArac.TabIndex = 10;
            this.cmbArac.SelectedIndexChanged += new System.EventHandler(this.cmbArac_SelectedIndexChanged);
            // 
            // lblToplamÜcret
            // 
            this.lblToplamÜcret.AutoSize = true;
            this.lblToplamÜcret.Font = new System.Drawing.Font("Segoe UI", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToplamÜcret.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblToplamÜcret.Location = new System.Drawing.Point(144, 311);
            this.lblToplamÜcret.Name = "lblToplamÜcret";
            this.lblToplamÜcret.Size = new System.Drawing.Size(21, 20);
            this.lblToplamÜcret.TabIndex = 9;
            this.lblToplamÜcret.Text = "...";
            this.lblToplamÜcret.Click += new System.EventHandler(this.lblToplamÜcret_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label6.Location = new System.Drawing.Point(39, 311);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(114, 20);
            this.label6.TabIndex = 8;
            this.label6.Text = "Toplam Ücret: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label5.Location = new System.Drawing.Point(38, 228);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 20);
            this.label5.TabIndex = 7;
            this.label5.Text = "kilometre";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label4.Location = new System.Drawing.Point(38, 180);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "Sigorta";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label3.Location = new System.Drawing.Point(38, 132);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 20);
            this.label3.TabIndex = 5;
            this.label3.Text = "Gün";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label2.Location = new System.Drawing.Point(38, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "Müşteri";
            // 
            // btnIadeAl
            // 
            this.btnIadeAl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(40)))), ((int)(((byte)(217)))));
            this.btnIadeAl.FlatAppearance.BorderSize = 0;
            this.btnIadeAl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIadeAl.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIadeAl.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnIadeAl.Location = new System.Drawing.Point(147, 399);
            this.btnIadeAl.Name = "btnIadeAl";
            this.btnIadeAl.Size = new System.Drawing.Size(90, 32);
            this.btnIadeAl.TabIndex = 3;
            this.btnIadeAl.Text = "İade Al";
            this.btnIadeAl.UseVisualStyleBackColor = false;
            this.btnIadeAl.Click += new System.EventHandler(this.btnIadeAl_Click);
            // 
            // btnKirala
            // 
            this.btnKirala.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(40)))), ((int)(((byte)(217)))));
            this.btnKirala.FlatAppearance.BorderSize = 0;
            this.btnKirala.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKirala.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKirala.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnKirala.Location = new System.Drawing.Point(37, 399);
            this.btnKirala.Name = "btnKirala";
            this.btnKirala.Size = new System.Drawing.Size(90, 32);
            this.btnKirala.TabIndex = 2;
            this.btnKirala.Text = "Kirala";
            this.btnKirala.UseVisualStyleBackColor = false;
            this.btnKirala.Click += new System.EventHandler(this.btnKirala_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(38, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Araç";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label7.Location = new System.Drawing.Point(33, 35);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(96, 20);
            this.label7.TabIndex = 15;
            this.label7.Text = "Kiralamalar";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.panel2.Controls.Add(this.lstKialamalar);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Location = new System.Drawing.Point(510, 23);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(464, 510);
            this.panel2.TabIndex = 16;
            // 
            // lstKialamalar
            // 
            this.lstKialamalar.FormattingEnabled = true;
            this.lstKialamalar.Location = new System.Drawing.Point(35, 70);
            this.lstKialamalar.Margin = new System.Windows.Forms.Padding(2);
            this.lstKialamalar.Name = "lstKialamalar";
            this.lstKialamalar.Size = new System.Drawing.Size(397, 407);
            this.lstKialamalar.TabIndex = 27;
            this.lstKialamalar.SelectedIndexChanged += new System.EventHandler(this.lstKialamalar_SelectedIndexChanged);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(65)))), ((int)(((byte)(84)))));
            this.panel3.Location = new System.Drawing.Point(36, 64);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(396, 1);
            this.panel3.TabIndex = 16;
            // 
            // KiralamaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(998, 556);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "KiralamaForm";
            this.Text = "KiralamaForm";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnIadeAl;
        private System.Windows.Forms.Button btnKirala;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblToplamÜcret;
        private System.Windows.Forms.ComboBox cmbKm;
        private System.Windows.Forms.ComboBox cmbSigorta;
        private System.Windows.Forms.ComboBox cmbGun;
        private System.Windows.Forms.ComboBox cmbMusteri;
        private System.Windows.Forms.ComboBox cmbArac;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.ListBox lstKialamalar;
        private System.Windows.Forms.Button btnBakim;
    }
}