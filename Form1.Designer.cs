namespace YMH219_Chatbot
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblBaslik = new Label();
            lblAltBaslik = new Label();
            lblDurum = new Label();
            lblModel = new Label();
            cmbModel = new ComboBox();
            btnModelYenile = new Button();
            lblRol = new Label();
            cmbRol = new ComboBox();
            lblSistem = new Label();
            txtSistem = new TextBox();
            lblBilgi = new Label();
            btnKaydet = new Button();
            btnYukle = new Button();
            btnTemizle = new Button();
            rtbSohbet = new RichTextBox();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(17, 24, 39);
            lblBaslik.Location = new Point(76, 14);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Sohbet Botu";
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.Font = new Font("Segoe UI", 10F);
            lblAltBaslik.ForeColor = Color.FromArgb(107, 114, 128);
            lblAltBaslik.Location = new Point(79, 52);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "Ollama ile yerel büyük dil modeli · C# / .NET";
            // 
            // lblDurum
            // 
            lblDurum.BackColor = Color.FromArgb(229, 231, 235);
            lblDurum.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblDurum.ForeColor = Color.FromArgb(55, 65, 81);
            lblDurum.Location = new Point(796, 28);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(180, 30);
            lblDurum.TabIndex = 2;
            lblDurum.Text = "● Kontrol ediliyor";
            lblDurum.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.BackColor = Color.White;
            lblModel.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblModel.ForeColor = Color.FromArgb(55, 65, 81);
            lblModel.Location = new Point(40, 108);
            lblModel.Name = "lblModel";
            lblModel.TabIndex = 3;
            lblModel.Text = "Model";
            // 
            // cmbModel
            // 
            cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModel.FlatStyle = FlatStyle.Flat;
            cmbModel.Font = new Font("Segoe UI", 10F);
            cmbModel.Location = new Point(40, 132);
            cmbModel.Name = "cmbModel";
            cmbModel.Size = new Size(184, 31);
            cmbModel.TabIndex = 4;
            // 
            // btnModelYenile
            // 
            btnModelYenile.BackColor = Color.FromArgb(238, 242, 255);
            btnModelYenile.Cursor = Cursors.Hand;
            btnModelYenile.FlatAppearance.BorderSize = 0;
            btnModelYenile.FlatStyle = FlatStyle.Flat;
            btnModelYenile.Font = new Font("Segoe UI Symbol", 11F, FontStyle.Bold);
            btnModelYenile.ForeColor = Color.FromArgb(79, 70, 229);
            btnModelYenile.Location = new Point(230, 131);
            btnModelYenile.Name = "btnModelYenile";
            btnModelYenile.Size = new Size(38, 31);
            btnModelYenile.TabIndex = 5;
            btnModelYenile.Text = "↻";
            btnModelYenile.UseVisualStyleBackColor = false;
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.BackColor = Color.White;
            lblRol.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblRol.ForeColor = Color.FromArgb(55, 65, 81);
            lblRol.Location = new Point(40, 176);
            lblRol.Name = "lblRol";
            lblRol.TabIndex = 6;
            lblRol.Text = "Bot rolü";
            // 
            // cmbRol
            // 
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.FlatStyle = FlatStyle.Flat;
            cmbRol.Font = new Font("Segoe UI", 10F);
            cmbRol.Location = new Point(40, 200);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(228, 31);
            cmbRol.TabIndex = 7;
            // 
            // lblSistem
            // 
            lblSistem.AutoSize = true;
            lblSistem.BackColor = Color.White;
            lblSistem.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblSistem.ForeColor = Color.FromArgb(55, 65, 81);
            lblSistem.Location = new Point(40, 244);
            lblSistem.Name = "lblSistem";
            lblSistem.TabIndex = 8;
            lblSistem.Text = "Sistem talimatı";
            // 
            // txtSistem
            // 
            txtSistem.BackColor = Color.FromArgb(249, 250, 251);
            txtSistem.BorderStyle = BorderStyle.FixedSingle;
            txtSistem.Font = new Font("Segoe UI", 9.75F);
            txtSistem.ForeColor = Color.FromArgb(31, 41, 55);
            txtSistem.Location = new Point(40, 268);
            txtSistem.Multiline = true;
            txtSistem.Name = "txtSistem";
            txtSistem.ScrollBars = ScrollBars.Vertical;
            txtSistem.Size = new Size(228, 140);
            txtSistem.TabIndex = 9;
            // 
            // lblBilgi
            // 
            lblBilgi.BackColor = Color.White;
            lblBilgi.Font = new Font("Segoe UI", 9F);
            lblBilgi.ForeColor = Color.FromArgb(107, 114, 128);
            lblBilgi.Location = new Point(40, 420);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(228, 44);
            lblBilgi.TabIndex = 10;
            lblBilgi.Text = "0 mesaj";
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(238, 242, 255);
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.FromArgb(67, 56, 202);
            btnKaydet.Location = new Point(40, 474);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(228, 38);
            btnKaydet.TabIndex = 11;
            btnKaydet.Text = "Sohbeti Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            // 
            // btnYukle
            // 
            btnYukle.BackColor = Color.FromArgb(238, 242, 255);
            btnYukle.Cursor = Cursors.Hand;
            btnYukle.FlatAppearance.BorderSize = 0;
            btnYukle.FlatStyle = FlatStyle.Flat;
            btnYukle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnYukle.ForeColor = Color.FromArgb(67, 56, 202);
            btnYukle.Location = new Point(40, 518);
            btnYukle.Name = "btnYukle";
            btnYukle.Size = new Size(228, 38);
            btnYukle.TabIndex = 12;
            btnYukle.Text = "Sohbet Aç";
            btnYukle.UseVisualStyleBackColor = false;
            // 
            // btnTemizle
            // 
            btnTemizle.BackColor = Color.FromArgb(254, 242, 242);
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnTemizle.ForeColor = Color.FromArgb(185, 28, 28);
            btnTemizle.Location = new Point(40, 562);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(228, 38);
            btnTemizle.TabIndex = 13;
            btnTemizle.Text = "Geçmişi Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            // 
            // rtbSohbet
            // 
            rtbSohbet.BackColor = Color.White;
            rtbSohbet.BorderStyle = BorderStyle.None;
            rtbSohbet.Font = new Font("Segoe UI", 10.5F);
            rtbSohbet.ForeColor = Color.FromArgb(31, 41, 55);
            rtbSohbet.Location = new Point(316, 108);
            rtbSohbet.Name = "rtbSohbet";
            rtbSohbet.ReadOnly = true;
            rtbSohbet.Size = new Size(644, 404);
            rtbSohbet.TabIndex = 14;
            rtbSohbet.Text = "";
            // 
            // txtMesaj
            // 
            txtMesaj.BackColor = Color.White;
            txtMesaj.BorderStyle = BorderStyle.None;
            txtMesaj.Font = new Font("Segoe UI", 11F);
            txtMesaj.ForeColor = Color.FromArgb(17, 24, 39);
            txtMesaj.Location = new Point(316, 556);
            txtMesaj.Multiline = true;
            txtMesaj.Name = "txtMesaj";
            txtMesaj.PlaceholderText = "Mesajını yaz…  (Enter: gönder · Shift+Enter: yeni satır)";
            txtMesaj.ScrollBars = ScrollBars.Vertical;
            txtMesaj.Size = new Size(484, 44);
            txtMesaj.TabIndex = 15;
            // 
            // btnGonder
            // 
            btnGonder.BackColor = Color.FromArgb(79, 70, 229);
            btnGonder.Cursor = Cursors.Hand;
            btnGonder.FlatAppearance.BorderSize = 0;
            btnGonder.FlatStyle = FlatStyle.Flat;
            btnGonder.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGonder.ForeColor = Color.White;
            btnGonder.Location = new Point(812, 552);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(148, 52);
            btnGonder.TabIndex = 16;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 248);
            ClientSize = new Size(1000, 640);
            Controls.Add(btnGonder);
            Controls.Add(txtMesaj);
            Controls.Add(rtbSohbet);
            Controls.Add(btnTemizle);
            Controls.Add(btnYukle);
            Controls.Add(btnKaydet);
            Controls.Add(lblBilgi);
            Controls.Add(txtSistem);
            Controls.Add(lblSistem);
            Controls.Add(cmbRol);
            Controls.Add(lblRol);
            Controls.Add(btnModelYenile);
            Controls.Add(cmbModel);
            Controls.Add(lblModel);
            Controls.Add(lblDurum);
            Controls.Add(lblAltBaslik);
            Controls.Add(lblBaslik);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 Chatbot";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblDurum;
        private Label lblModel;
        private ComboBox cmbModel;
        private Button btnModelYenile;
        private Label lblRol;
        private ComboBox cmbRol;
        private Label lblSistem;
        private TextBox txtSistem;
        private Label lblBilgi;
        private Button btnKaydet;
        private Button btnYukle;
        private Button btnTemizle;
        private RichTextBox rtbSohbet;
        private TextBox txtMesaj;
        private Button btnGonder;
    }
}