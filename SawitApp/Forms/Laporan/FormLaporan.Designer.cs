namespace SawitApp
{
    partial class FormLaporan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.lblJudul = new System.Windows.Forms.Label();
            this.lblDari = new System.Windows.Forms.Label();
            this.dtpDari = new System.Windows.Forms.DateTimePicker();
            this.lblSampai = new System.Windows.Forms.Label();
            this.dtpSampai = new System.Windows.Forms.DateTimePicker();
            this.lblKebun = new System.Windows.Forms.Label();
            this.cmbKebun = new System.Windows.Forms.ComboBox();
            this.btnTampilkan = new SawitApp.RoundedButton();
            this.lblKotor = new System.Windows.Forms.Label();
            this.lblKeluar = new System.Windows.Forms.Label();
            this.lblBersih = new System.Windows.Forms.Label();
            this.lblPanen = new System.Windows.Forms.Label();
            this.dgvPanen = new System.Windows.Forms.DataGridView();
            this.lblPengeluaran = new System.Windows.Forms.Label();
            this.dgvPengeluaran = new System.Windows.Forms.DataGridView();
            this.btnTutup = new SawitApp.RoundedButton();
            this.SuspendLayout();
            // lblJudul
            this.lblJudul.Location = new System.Drawing.Point(15, 10);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.UseMnemonic = false;
            this.lblJudul.Size = new System.Drawing.Size(600, 32);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Laporan Hasil Panen & Keuangan";
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblJudul.ForeColor = System.Drawing.Color.FromArgb(38, 58, 56);
            // lblDari
            this.lblDari.Location = new System.Drawing.Point(15, 55);
            this.lblDari.Name = "lblDari";
            this.lblDari.Size = new System.Drawing.Size(30, 16);
            this.lblDari.TabIndex = 1;
            this.lblDari.Text = "Dari";
            // dtpDari
            this.dtpDari.Location = new System.Drawing.Point(48, 51);
            this.dtpDari.Name = "dtpDari";
            this.dtpDari.Size = new System.Drawing.Size(105, 20);
            this.dtpDari.TabIndex = 2;
            this.dtpDari.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            // lblSampai
            this.lblSampai.Location = new System.Drawing.Point(165, 55);
            this.lblSampai.Name = "lblSampai";
            this.lblSampai.Size = new System.Drawing.Size(45, 16);
            this.lblSampai.TabIndex = 3;
            this.lblSampai.Text = "Sampai";
            // dtpSampai
            this.dtpSampai.Location = new System.Drawing.Point(213, 51);
            this.dtpSampai.Name = "dtpSampai";
            this.dtpSampai.Size = new System.Drawing.Size(105, 20);
            this.dtpSampai.TabIndex = 4;
            this.dtpSampai.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            // lblKebun
            this.lblKebun.Location = new System.Drawing.Point(332, 55);
            this.lblKebun.Name = "lblKebun";
            this.lblKebun.Size = new System.Drawing.Size(40, 16);
            this.lblKebun.TabIndex = 5;
            this.lblKebun.Text = "Kebun";
            // cmbKebun
            this.cmbKebun.Location = new System.Drawing.Point(375, 51);
            this.cmbKebun.Name = "cmbKebun";
            this.cmbKebun.Size = new System.Drawing.Size(230, 21);
            this.cmbKebun.TabIndex = 6;
            this.cmbKebun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // btnTampilkan
            this.btnTampilkan.Location = new System.Drawing.Point(615, 49);
            this.btnTampilkan.Name = "btnTampilkan";
            this.btnTampilkan.Size = new System.Drawing.Size(130, 25);
            this.btnTampilkan.TabIndex = 7;
            this.btnTampilkan.Text = "Tampilkan";
            this.btnTampilkan.BackColor = System.Drawing.Color.FromArgb(40, 92, 74);
            this.btnTampilkan.ForeColor = System.Drawing.Color.White;
            this.btnTampilkan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(32, 68, 58);
            this.btnTampilkan.UseVisualStyleBackColor = false;
            this.btnTampilkan.Click += new System.EventHandler(this.btnTampilkan_Click);
            // lblKotor
            this.lblKotor.Location = new System.Drawing.Point(15, 85);
            this.lblKotor.Name = "lblKotor";
            this.lblKotor.Size = new System.Drawing.Size(238, 56);
            this.lblKotor.TabIndex = 8;
            this.lblKotor.Text = "Pendapatan Kotor\nRp 0";
            this.lblKotor.BackColor = System.Drawing.Color.FromArgb(40, 92, 74);
            this.lblKotor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblKotor.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblKotor.ForeColor = System.Drawing.Color.White;
            // lblKeluar
            this.lblKeluar.Location = new System.Drawing.Point(261, 85);
            this.lblKeluar.Name = "lblKeluar";
            this.lblKeluar.Size = new System.Drawing.Size(238, 56);
            this.lblKeluar.TabIndex = 9;
            this.lblKeluar.Text = "Total Pengeluaran\nRp 0";
            this.lblKeluar.BackColor = System.Drawing.Color.FromArgb(214, 107, 107);
            this.lblKeluar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblKeluar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblKeluar.ForeColor = System.Drawing.Color.White;
            // lblBersih
            this.lblBersih.Location = new System.Drawing.Point(507, 85);
            this.lblBersih.Name = "lblBersih";
            this.lblBersih.Size = new System.Drawing.Size(238, 56);
            this.lblBersih.TabIndex = 10;
            this.lblBersih.Text = "Pendapatan Bersih\nRp 0";
            this.lblBersih.BackColor = System.Drawing.Color.FromArgb(24, 61, 50);
            this.lblBersih.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBersih.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBersih.ForeColor = System.Drawing.Color.White;
            // lblPanen
            this.lblPanen.Location = new System.Drawing.Point(15, 154);
            this.lblPanen.Name = "lblPanen";
            this.lblPanen.Size = new System.Drawing.Size(400, 18);
            this.lblPanen.TabIndex = 11;
            this.lblPanen.Text = "Hasil Panen";
            this.lblPanen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPanen.ForeColor = System.Drawing.Color.FromArgb(38, 58, 56);
            // dgvPanen
            this.dgvPanen.Location = new System.Drawing.Point(15, 176);
            this.dgvPanen.Name = "dgvPanen";
            this.dgvPanen.Size = new System.Drawing.Size(730, 170);
            this.dgvPanen.TabIndex = 12;
            this.dgvPanen.AllowUserToAddRows = false;
            this.dgvPanen.AllowUserToDeleteRows = false;
            this.dgvPanen.ReadOnly = true;
            this.dgvPanen.RowHeadersVisible = false;
            this.dgvPanen.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPanen.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPanen.BackgroundColor = System.Drawing.Color.White;
            this.dgvPanen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPanen.EnableHeadersVisualStyles = false;
            this.dgvPanen.GridColor = System.Drawing.Color.FromArgb(227, 234, 229);
            this.dgvPanen.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(40, 92, 74);
            this.dgvPanen.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvPanen.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(40, 92, 74);
            this.dgvPanen.ColumnHeadersHeight = 29;
            this.dgvPanen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPanen.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(247, 249, 247);
            this.dgvPanen.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 58, 56);
            this.dgvPanen.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(143, 175, 155);
            this.dgvPanen.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(24, 61, 50);
            // lblPengeluaran
            this.lblPengeluaran.Location = new System.Drawing.Point(15, 358);
            this.lblPengeluaran.Name = "lblPengeluaran";
            this.lblPengeluaran.Size = new System.Drawing.Size(400, 18);
            this.lblPengeluaran.TabIndex = 13;
            this.lblPengeluaran.Text = "Rincian Pengeluaran";
            this.lblPengeluaran.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPengeluaran.ForeColor = System.Drawing.Color.FromArgb(38, 58, 56);
            // dgvPengeluaran
            this.dgvPengeluaran.Location = new System.Drawing.Point(15, 380);
            this.dgvPengeluaran.Name = "dgvPengeluaran";
            this.dgvPengeluaran.Size = new System.Drawing.Size(730, 160);
            this.dgvPengeluaran.TabIndex = 14;
            this.dgvPengeluaran.AllowUserToAddRows = false;
            this.dgvPengeluaran.AllowUserToDeleteRows = false;
            this.dgvPengeluaran.ReadOnly = true;
            this.dgvPengeluaran.RowHeadersVisible = false;
            this.dgvPengeluaran.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPengeluaran.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPengeluaran.BackgroundColor = System.Drawing.Color.White;
            this.dgvPengeluaran.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPengeluaran.EnableHeadersVisualStyles = false;
            this.dgvPengeluaran.GridColor = System.Drawing.Color.FromArgb(227, 234, 229);
            this.dgvPengeluaran.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(40, 92, 74);
            this.dgvPengeluaran.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvPengeluaran.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(40, 92, 74);
            this.dgvPengeluaran.ColumnHeadersHeight = 29;
            this.dgvPengeluaran.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPengeluaran.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(247, 249, 247);
            this.dgvPengeluaran.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 58, 56);
            this.dgvPengeluaran.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(143, 175, 155);
            this.dgvPengeluaran.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(24, 61, 50);
            // btnTutup
            this.btnTutup.Location = new System.Drawing.Point(677, 550);
            this.btnTutup.Name = "btnTutup";
            this.btnTutup.Size = new System.Drawing.Size(68, 26);
            this.btnTutup.TabIndex = 15;
            this.btnTutup.Text = "Tutup";
            this.btnTutup.BackColor = System.Drawing.Color.FromArgb(38, 58, 56);
            this.btnTutup.ForeColor = System.Drawing.Color.White;
            this.btnTutup.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(24, 38, 37);
            this.btnTutup.UseVisualStyleBackColor = false;
            this.btnTutup.Click += new System.EventHandler(this.btnTutup_Click);
            // FormLaporan
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(247, 249, 247);
            this.ClientSize = new System.Drawing.Size(760, 590);
            this.Controls.Add(this.lblJudul);
            this.Controls.Add(this.lblDari);
            this.Controls.Add(this.dtpDari);
            this.Controls.Add(this.lblSampai);
            this.Controls.Add(this.dtpSampai);
            this.Controls.Add(this.lblKebun);
            this.Controls.Add(this.cmbKebun);
            this.Controls.Add(this.btnTampilkan);
            this.Controls.Add(this.lblKotor);
            this.Controls.Add(this.lblKeluar);
            this.Controls.Add(this.lblBersih);
            this.Controls.Add(this.lblPanen);
            this.Controls.Add(this.dgvPanen);
            this.Controls.Add(this.lblPengeluaran);
            this.Controls.Add(this.dgvPengeluaran);
            this.Controls.Add(this.btnTutup);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FormLaporan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Laporan Hasil Panen & Keuangan";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblDari;
        private System.Windows.Forms.DateTimePicker dtpDari;
        private System.Windows.Forms.Label lblSampai;
        private System.Windows.Forms.DateTimePicker dtpSampai;
        private System.Windows.Forms.Label lblKebun;
        private System.Windows.Forms.ComboBox cmbKebun;
        private SawitApp.RoundedButton btnTampilkan;
        private System.Windows.Forms.Label lblKotor;
        private System.Windows.Forms.Label lblKeluar;
        private System.Windows.Forms.Label lblBersih;
        private System.Windows.Forms.Label lblPanen;
        private System.Windows.Forms.DataGridView dgvPanen;
        private System.Windows.Forms.Label lblPengeluaran;
        private System.Windows.Forms.DataGridView dgvPengeluaran;
        private SawitApp.RoundedButton btnTutup;
    }
}
