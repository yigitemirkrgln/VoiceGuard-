namespace DeepFakeVcDetectorBeta.Formlar
{
    partial class frmAyarlar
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
            System.Windows.Forms.Button btnAyarKaydet;
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.tbEsikDegeri = new System.Windows.Forms.TrackBar();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblEsikOrani = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbSesKayitSure = new System.Windows.Forms.ComboBox();
            this.cmbMikrofonAyari = new System.Windows.Forms.ComboBox();
            this.btnAyarVarsayilanaDon = new System.Windows.Forms.Button();
            this.btnAyarIptal = new System.Windows.Forms.Button();
            btnAyarKaydet = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbEsikDegeri)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(0, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(467, 37);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label1.Location = new System.Drawing.Point(12, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "AYARLAR";
            // 
            // tbEsikDegeri
            // 
            this.tbEsikDegeri.LargeChange = 1;
            this.tbEsikDegeri.Location = new System.Drawing.Point(16, 149);
            this.tbEsikDegeri.Maximum = 100;
            this.tbEsikDegeri.Minimum = 10;
            this.tbEsikDegeri.Name = "tbEsikDegeri";
            this.tbEsikDegeri.Size = new System.Drawing.Size(392, 45);
            this.tbEsikDegeri.TabIndex = 1;
            this.tbEsikDegeri.Value = 10;
            this.tbEsikDegeri.ValueChanged += new System.EventHandler(this.tbEsikDegeri_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label2.Location = new System.Drawing.Point(12, 57);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(249, 24);
            this.label2.TabIndex = 2;
            this.label2.Text = "[ ANALİZ VE HASSASİYET ]";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label3.Location = new System.Drawing.Point(12, 111);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(159, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "Deepfake Eşik Değeri :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label4.Location = new System.Drawing.Point(12, 197);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(231, 18);
            this.label4.TabIndex = 2;
            this.label4.Text = "(Bu oranın üstü \"Deepfake\" sayılır)";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label5.Location = new System.Drawing.Point(249, 198);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 18);
            this.label5.TabIndex = 2;
            this.label5.Text = "Oran :";
            // 
            // lblEsikOrani
            // 
            this.lblEsikOrani.AutoSize = true;
            this.lblEsikOrani.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblEsikOrani.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.lblEsikOrani.Location = new System.Drawing.Point(304, 198);
            this.lblEsikOrani.Name = "lblEsikOrani";
            this.lblEsikOrani.Size = new System.Drawing.Size(0, 18);
            this.lblEsikOrani.TabIndex = 2;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label6.Location = new System.Drawing.Point(11, 233);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(125, 24);
            this.label6.TabIndex = 2;
            this.label6.Text = "[ SES KAYIT ]";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label7.Location = new System.Drawing.Point(12, 272);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(75, 18);
            this.label7.TabIndex = 2;
            this.label7.Text = "Mikrofon :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label8.Location = new System.Drawing.Point(13, 315);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(92, 18);
            this.label8.TabIndex = 2;
            this.label8.Text = "Maks. Süre :";
            // 
            // cmbSesKayitSure
            // 
            this.cmbSesKayitSure.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbSesKayitSure.FormattingEnabled = true;
            this.cmbSesKayitSure.Items.AddRange(new object[] {
            "15 Saniye",
            "30 Saniye",
            "45 Saniye",
            "1 Dakika",
            "5 Daika",
            "10 Dakika"});
            this.cmbSesKayitSure.Location = new System.Drawing.Point(104, 315);
            this.cmbSesKayitSure.Name = "cmbSesKayitSure";
            this.cmbSesKayitSure.Size = new System.Drawing.Size(348, 26);
            this.cmbSesKayitSure.TabIndex = 3;
            // 
            // cmbMikrofonAyari
            // 
            this.cmbMikrofonAyari.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbMikrofonAyari.FormattingEnabled = true;
            this.cmbMikrofonAyari.Items.AddRange(new object[] {
            "Varsayılan Cihaz"});
            this.cmbMikrofonAyari.Location = new System.Drawing.Point(93, 272);
            this.cmbMikrofonAyari.Name = "cmbMikrofonAyari";
            this.cmbMikrofonAyari.Size = new System.Drawing.Size(348, 26);
            this.cmbMikrofonAyari.TabIndex = 3;
            // 
            // btnAyarVarsayilanaDon
            // 
            this.btnAyarVarsayilanaDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnAyarVarsayilanaDon.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAyarVarsayilanaDon.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAyarVarsayilanaDon.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnAyarVarsayilanaDon.Location = new System.Drawing.Point(324, 381);
            this.btnAyarVarsayilanaDon.Name = "btnAyarVarsayilanaDon";
            this.btnAyarVarsayilanaDon.Size = new System.Drawing.Size(117, 41);
            this.btnAyarVarsayilanaDon.TabIndex = 4;
            this.btnAyarVarsayilanaDon.Text = "VARSAYILANA DÖN";
            this.btnAyarVarsayilanaDon.UseVisualStyleBackColor = false;
            // 
            // btnAyarKaydet
            // 
            btnAyarKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            btnAyarKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            btnAyarKaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            btnAyarKaydet.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            btnAyarKaydet.Location = new System.Drawing.Point(15, 381);
            btnAyarKaydet.Name = "btnAyarKaydet";
            btnAyarKaydet.Size = new System.Drawing.Size(117, 41);
            btnAyarKaydet.TabIndex = 4;
            btnAyarKaydet.Text = "✓ KAYDET";
            btnAyarKaydet.UseVisualStyleBackColor = false;
            // 
            // btnAyarIptal
            // 
            this.btnAyarIptal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(29)))), ((int)(((byte)(72)))));
            this.btnAyarIptal.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAyarIptal.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAyarIptal.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnAyarIptal.Location = new System.Drawing.Point(172, 381);
            this.btnAyarIptal.Name = "btnAyarIptal";
            this.btnAyarIptal.Size = new System.Drawing.Size(117, 41);
            this.btnAyarIptal.TabIndex = 4;
            this.btnAyarIptal.Text = "✕ İPTAL";
            this.btnAyarIptal.UseVisualStyleBackColor = false;
            // 
            // frmAyarlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(464, 451);
            this.Controls.Add(this.btnAyarIptal);
            this.Controls.Add(btnAyarKaydet);
            this.Controls.Add(this.btnAyarVarsayilanaDon);
            this.Controls.Add(this.cmbMikrofonAyari);
            this.Controls.Add(this.cmbSesKayitSure);
            this.Controls.Add(this.lblEsikOrani);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbEsikDegeri);
            this.Controls.Add(this.panel1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAyarlar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Deepfake Voice Detector Beta - Ayarlar";
            this.Load += new System.EventHandler(this.frmAyarlar_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbEsikDegeri)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TrackBar tbEsikDegeri;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblEsikOrani;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmbSesKayitSure;
        private System.Windows.Forms.ComboBox cmbMikrofonAyari;
        private System.Windows.Forms.Button btnAyarVarsayilanaDon;
        private System.Windows.Forms.Button btnAyarIptal;
    }
}