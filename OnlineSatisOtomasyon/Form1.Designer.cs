namespace OnlineSatisOtomasyon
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
            this.lblTablo = new System.Windows.Forms.Label();
            this.cboTablo = new System.Windows.Forms.ComboBox();
            this.pnlAlanlar = new System.Windows.Forms.TableLayoutPanel();
            this.btnListele = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.lblRapor = new System.Windows.Forms.Label();
            this.cboRapor = new System.Windows.Forms.ComboBox();
            this.btnRapor = new System.Windows.Forms.Button();
            this.dgvVeriler = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVeriler)).BeginInit();
            this.SuspendLayout();
            // lblTablo
            this.lblTablo.Location = new System.Drawing.Point(20, 24);
            this.lblTablo.Name = "lblTablo";
            this.lblTablo.Size = new System.Drawing.Size(60, 20);
            this.lblTablo.TabIndex = 0;
            this.lblTablo.Text = "Tablo";
            // cboTablo
            this.cboTablo.Location = new System.Drawing.Point(90, 20);
            this.cboTablo.Name = "cboTablo";
            this.cboTablo.Size = new System.Drawing.Size(240, 24);
            this.cboTablo.TabIndex = 1;
            this.cboTablo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTablo.SelectedIndexChanged += new System.EventHandler(this.cboTablo_SelectedIndexChanged);
            // pnlAlanlar
            this.pnlAlanlar.Location = new System.Drawing.Point(20, 60);
            this.pnlAlanlar.Name = "pnlAlanlar";
            this.pnlAlanlar.Size = new System.Drawing.Size(340, 300);
            this.pnlAlanlar.TabIndex = 2;
            this.pnlAlanlar.ColumnCount = 2;
            this.pnlAlanlar.AutoScroll = true;
            this.pnlAlanlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlAlanlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            // btnListele
            this.btnListele.Location = new System.Drawing.Point(20, 375);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(105, 34);
            this.btnListele.TabIndex = 3;
            this.btnListele.Text = "Listele";
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            // btnEkle
            this.btnEkle.Location = new System.Drawing.Point(135, 375);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(105, 34);
            this.btnEkle.TabIndex = 4;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // btnGuncelle
            this.btnGuncelle.Location = new System.Drawing.Point(250, 375);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(105, 34);
            this.btnGuncelle.TabIndex = 5;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // btnSil
            this.btnSil.Location = new System.Drawing.Point(20, 420);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(105, 34);
            this.btnSil.TabIndex = 6;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // btnTemizle
            this.btnTemizle.Location = new System.Drawing.Point(135, 420);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(105, 34);
            this.btnTemizle.TabIndex = 7;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // lblRapor
            this.lblRapor.Location = new System.Drawing.Point(380, 24);
            this.lblRapor.Name = "lblRapor";
            this.lblRapor.Size = new System.Drawing.Size(60, 20);
            this.lblRapor.TabIndex = 8;
            this.lblRapor.Text = "Rapor";
            // cboRapor
            this.cboRapor.Location = new System.Drawing.Point(450, 20);
            this.cboRapor.Name = "cboRapor";
            this.cboRapor.Size = new System.Drawing.Size(260, 24);
            this.cboRapor.TabIndex = 9;
            this.cboRapor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // btnRapor
            this.btnRapor.Location = new System.Drawing.Point(725, 17);
            this.btnRapor.Name = "btnRapor";
            this.btnRapor.Size = new System.Drawing.Size(130, 30);
            this.btnRapor.TabIndex = 10;
            this.btnRapor.Text = "Raporu Göster";
            this.btnRapor.Click += new System.EventHandler(this.btnRapor_Click);
            // dgvVeriler
            this.dgvVeriler.Location = new System.Drawing.Point(380, 60);
            this.dgvVeriler.Name = "dgvVeriler";
            this.dgvVeriler.Size = new System.Drawing.Size(800, 500);
            this.dgvVeriler.TabIndex = 11;
            this.dgvVeriler.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvVeriler.ReadOnly = true;
            this.dgvVeriler.AllowUserToAddRows = false;
            this.dgvVeriler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVeriler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVeriler.RowHeadersWidth = 51;
            this.dgvVeriler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVeriler_CellClick);
            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 580);
            this.Controls.Add(this.lblTablo);
            this.Controls.Add(this.cboTablo);
            this.Controls.Add(this.pnlAlanlar);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.lblRapor);
            this.Controls.Add(this.cboRapor);
            this.Controls.Add(this.btnRapor);
            this.Controls.Add(this.dgvVeriler);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Online Satış Otomasyonu";
            ((System.ComponentModel.ISupportInitialize)(this.dgvVeriler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTablo;
        private System.Windows.Forms.ComboBox cboTablo;
        private System.Windows.Forms.TableLayoutPanel pnlAlanlar;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Label lblRapor;
        private System.Windows.Forms.ComboBox cboRapor;
        private System.Windows.Forms.Button btnRapor;
        private System.Windows.Forms.DataGridView dgvVeriler;
    }
}
