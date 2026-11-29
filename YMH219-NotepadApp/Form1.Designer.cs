namespace YMH219_NotepadApp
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
            lstNotlar = new System.Windows.Forms.ListBox();
            txtBaslik = new System.Windows.Forms.TextBox();
            rtbIcerik = new System.Windows.Forms.RichTextBox();
            lblTarih = new System.Windows.Forms.Label();
            btnYeni = new System.Windows.Forms.Button();
            btnKaydet = new System.Windows.Forms.Button();
            btnSil = new System.Windows.Forms.Button();
            btnDisaAktar = new System.Windows.Forms.Button();
            statusStrip = new System.Windows.Forms.StatusStrip();
            lblDurum = new System.Windows.Forms.ToolStripStatusLabel();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // lstNotlar
            lstNotlar.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            lstNotlar.Location = new System.Drawing.Point(12, 12);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new System.Drawing.Size(220, 424);
            lstNotlar.TabIndex = 0;
            lstNotlar.ItemHeight = 15;
            lstNotlar.IntegralHeight = false;
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;
            // txtBaslik
            txtBaslik.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            txtBaslik.Location = new System.Drawing.Point(244, 12);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new System.Drawing.Size(544, 23);
            txtBaslik.TabIndex = 1;
            txtBaslik.PlaceholderText = "Başlık";
            txtBaslik.TextChanged += MetinDegisti;
            // rtbIcerik
            rtbIcerik.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            rtbIcerik.Location = new System.Drawing.Point(244, 44);
            rtbIcerik.Name = "rtbIcerik";
            rtbIcerik.Size = new System.Drawing.Size(544, 326);
            rtbIcerik.TabIndex = 2;
            rtbIcerik.TextChanged += MetinDegisti;
            // lblTarih
            lblTarih.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            lblTarih.AutoSize = false;
            lblTarih.Location = new System.Drawing.Point(244, 378);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new System.Drawing.Size(544, 18);
            lblTarih.TabIndex = 3;
            // btnYeni
            btnYeni.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            btnYeni.Location = new System.Drawing.Point(244, 404);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new System.Drawing.Size(90, 32);
            btnYeni.TabIndex = 4;
            btnYeni.Text = "Yeni";
            btnYeni.UseVisualStyleBackColor = true;
            btnYeni.Click += btnYeni_Click;
            // btnKaydet
            btnKaydet.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            btnKaydet.Location = new System.Drawing.Point(342, 404);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(90, 32);
            btnKaydet.TabIndex = 5;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // btnSil
            btnSil.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            btnSil.Location = new System.Drawing.Point(440, 404);
            btnSil.Name = "btnSil";
            btnSil.Size = new System.Drawing.Size(90, 32);
            btnSil.TabIndex = 6;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // btnDisaAktar
            btnDisaAktar.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            btnDisaAktar.Location = new System.Drawing.Point(538, 404);
            btnDisaAktar.Name = "btnDisaAktar";
            btnDisaAktar.Size = new System.Drawing.Size(140, 32);
            btnDisaAktar.TabIndex = 7;
            btnDisaAktar.Text = "Dışa Aktar (.txt)";
            btnDisaAktar.UseVisualStyleBackColor = true;
            btnDisaAktar.Click += btnDisaAktar_Click;
            // statusStrip
            statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { lblDurum });
            statusStrip.Location = new System.Drawing.Point(0, 448);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new System.Drawing.Size(800, 22);
            // lblDurum
            lblDurum.Name = "lblDurum";
            lblDurum.Text = "Hazır";
            // Form1
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 470);
            Controls.Add(lstNotlar);
            Controls.Add(txtBaslik);
            Controls.Add(rtbIcerik);
            Controls.Add(lblTarih);
            Controls.Add(btnYeni);
            Controls.Add(btnKaydet);
            Controls.Add(btnSil);
            Controls.Add(btnDisaAktar);
            Controls.Add(statusStrip);
            MinimumSize = new System.Drawing.Size(720, 400);
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Not Defteri";
            Load += Form1_Load;
            FormClosing += Form1_FormClosing;
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ListBox lstNotlar;
        private System.Windows.Forms.TextBox txtBaslik;
        private System.Windows.Forms.RichTextBox rtbIcerik;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.Button btnYeni;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnDisaAktar;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblDurum;
    }
}
