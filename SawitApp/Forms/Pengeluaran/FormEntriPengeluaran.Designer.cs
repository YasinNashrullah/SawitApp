namespace SawitApp
{
    partial class FormEntriPengeluaran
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
            this.lblKebun = new System.Windows.Forms.Label();
            this.cmbKebun = new System.Windows.Forms.ComboBox();
            this.lblPengguna = new System.Windows.Forms.Label();
            this.cmbPengguna = new System.Windows.Forms.ComboBox();
            this.lblTarif = new System.Windows.Forms.Label();
            this.cmbTarif = new System.Windows.Forms.ComboBox();
            this.lblJenisBiaya = new System.Windows.Forms.Label();
            this.cmbJenisBiaya = new System.Windows.Forms.ComboBox();
            this.lblTanggalPengeluaran = new System.Windows.Forms.Label();
            this.dtpTanggalPengeluaran = new System.Windows.Forms.DateTimePicker();
            this.lblJumlah = new System.Windows.Forms.Label();
            this.txtJumlah = new System.Windows.Forms.TextBox();
            this.lblTotalBiaya = new System.Windows.Forms.Label();
            this.txtTotalBiaya = new System.Windows.Forms.TextBox();
            this.btnSimpan = new SawitApp.RoundedButton();
            this.btnBatal = new SawitApp.RoundedButton();
            this.SuspendLayout();
            // 
            // lblJudul
            // 
            this.lblJudul.AutoSize = true;
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblJudul.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(58)))), ((int)(((byte)(56)))));
            this.lblJudul.Location = new System.Drawing.Point(19, 12);
            this.lblJudul.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(222, 25);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Form Data Pengeluaran";
            // 
            // lblKebun
            // 
            this.lblKebun.AutoSize = true;
            this.lblKebun.Location = new System.Drawing.Point(22, 55);
            this.lblKebun.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblKebun.Name = "lblKebun";
            this.lblKebun.Size = new System.Drawing.Size(38, 13);
            this.lblKebun.TabIndex = 1;
            this.lblKebun.Text = "Kebun";
            // 
            // cmbKebun
            // 
            this.cmbKebun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKebun.Location = new System.Drawing.Point(142, 53);
            this.cmbKebun.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbKebun.Name = "cmbKebun";
            this.cmbKebun.Size = new System.Drawing.Size(211, 21);
            this.cmbKebun.TabIndex = 2;
            // 
            // lblPengguna
            // 
            this.lblPengguna.AutoSize = true;
            this.lblPengguna.Location = new System.Drawing.Point(22, 89);
            this.lblPengguna.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPengguna.Name = "lblPengguna";
            this.lblPengguna.Size = new System.Drawing.Size(46, 13);
            this.lblPengguna.TabIndex = 3;
            this.lblPengguna.Text = "Petugas";
            // 
            // cmbPengguna
            // 
            this.cmbPengguna.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPengguna.Location = new System.Drawing.Point(142, 87);
            this.cmbPengguna.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbPengguna.Name = "cmbPengguna";
            this.cmbPengguna.Size = new System.Drawing.Size(211, 21);
            this.cmbPengguna.TabIndex = 4;
            // 
            // lblTarif
            // 
            this.lblTarif.AutoSize = true;
            this.lblTarif.Location = new System.Drawing.Point(22, 124);
            this.lblTarif.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTarif.Name = "lblTarif";
            this.lblTarif.Size = new System.Drawing.Size(76, 13);
            this.lblTarif.TabIndex = 5;
            this.lblTarif.Text = "Tarif (opsional)";
            // 
            // cmbTarif
            // 
            this.cmbTarif.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTarif.Location = new System.Drawing.Point(142, 121);
            this.cmbTarif.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbTarif.Name = "cmbTarif";
            this.cmbTarif.Size = new System.Drawing.Size(211, 21);
            this.cmbTarif.TabIndex = 6;
            // 
            // lblJenisBiaya
            // 
            this.lblJenisBiaya.AutoSize = true;
            this.lblJenisBiaya.Location = new System.Drawing.Point(22, 158);
            this.lblJenisBiaya.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblJenisBiaya.Name = "lblJenisBiaya";
            this.lblJenisBiaya.Size = new System.Drawing.Size(60, 13);
            this.lblJenisBiaya.TabIndex = 7;
            this.lblJenisBiaya.Text = "Jenis Biaya";
            // 
            // cmbJenisBiaya
            // 
            this.cmbJenisBiaya.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbJenisBiaya.Location = new System.Drawing.Point(142, 155);
            this.cmbJenisBiaya.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbJenisBiaya.Name = "cmbJenisBiaya";
            this.cmbJenisBiaya.Size = new System.Drawing.Size(211, 21);
            this.cmbJenisBiaya.TabIndex = 8;
            // 
            // lblTanggalPengeluaran
            // 
            this.lblTanggalPengeluaran.AutoSize = true;
            this.lblTanggalPengeluaran.Location = new System.Drawing.Point(22, 192);
            this.lblTanggalPengeluaran.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTanggalPengeluaran.Name = "lblTanggalPengeluaran";
            this.lblTanggalPengeluaran.Size = new System.Drawing.Size(46, 13);
            this.lblTanggalPengeluaran.TabIndex = 9;
            this.lblTanggalPengeluaran.Text = "Tanggal";
            // 
            // dtpTanggalPengeluaran
            // 
            this.dtpTanggalPengeluaran.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTanggalPengeluaran.Location = new System.Drawing.Point(142, 189);
            this.dtpTanggalPengeluaran.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpTanggalPengeluaran.Name = "dtpTanggalPengeluaran";
            this.dtpTanggalPengeluaran.Size = new System.Drawing.Size(211, 20);
            this.dtpTanggalPengeluaran.TabIndex = 10;
            // 
            // lblJumlah
            // 
            this.lblJumlah.AutoSize = true;
            this.lblJumlah.Location = new System.Drawing.Point(22, 226);
            this.lblJumlah.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblJumlah.Name = "lblJumlah";
            this.lblJumlah.Size = new System.Drawing.Size(40, 13);
            this.lblJumlah.TabIndex = 11;
            this.lblJumlah.Text = "Jumlah";
            // 
            // txtJumlah
            // 
            this.txtJumlah.Location = new System.Drawing.Point(142, 223);
            this.txtJumlah.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtJumlah.Name = "txtJumlah";
            this.txtJumlah.Size = new System.Drawing.Size(211, 20);
            this.txtJumlah.TabIndex = 12;
            // 
            // lblTotalBiaya
            // 
            this.lblTotalBiaya.AutoSize = true;
            this.lblTotalBiaya.Location = new System.Drawing.Point(22, 260);
            this.lblTotalBiaya.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalBiaya.Name = "lblTotalBiaya";
            this.lblTotalBiaya.Size = new System.Drawing.Size(83, 13);
            this.lblTotalBiaya.TabIndex = 13;
            this.lblTotalBiaya.Text = "Total Biaya (Rp)";
            // 
            // txtTotalBiaya
            // 
            this.txtTotalBiaya.Location = new System.Drawing.Point(142, 258);
            this.txtTotalBiaya.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtTotalBiaya.Name = "txtTotalBiaya";
            this.txtTotalBiaya.ReadOnly = true;
            this.txtTotalBiaya.Size = new System.Drawing.Size(211, 20);
            this.txtTotalBiaya.TabIndex = 14;
            this.txtTotalBiaya.Text = "(dihitung otomatis)";
            // 
            // btnSimpan
            // 
            this.btnSimpan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(92)))), ((int)(((byte)(74)))));
            this.btnSimpan.BorderColor = System.Drawing.Color.Transparent;
            this.btnSimpan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSimpan.FlatAppearance.BorderSize = 0;
            this.btnSimpan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(68)))), ((int)(((byte)(58)))));
            this.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSimpan.ForeColor = System.Drawing.Color.White;
            this.btnSimpan.Location = new System.Drawing.Point(142, 304);
            this.btnSimpan.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Radius = 10;
            this.btnSimpan.Size = new System.Drawing.Size(75, 26);
            this.btnSimpan.TabIndex = 15;
            this.btnSimpan.Text = "Simpan";
            this.btnSimpan.UseVisualStyleBackColor = false;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // btnBatal
            // 
            this.btnBatal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.btnBatal.BorderColor = System.Drawing.Color.Transparent;
            this.btnBatal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBatal.FlatAppearance.BorderSize = 0;
            this.btnBatal.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.btnBatal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBatal.ForeColor = System.Drawing.Color.White;
            this.btnBatal.Location = new System.Drawing.Point(225, 304);
            this.btnBatal.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnBatal.Name = "btnBatal";
            this.btnBatal.Radius = 10;
            this.btnBatal.Size = new System.Drawing.Size(75, 26);
            this.btnBatal.TabIndex = 16;
            this.btnBatal.Text = "Batal";
            this.btnBatal.UseVisualStyleBackColor = false;
            this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);
            // 
            // FormEntriPengeluaran
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(382, 353);
            this.Controls.Add(this.lblJudul);
            this.Controls.Add(this.lblKebun);
            this.Controls.Add(this.cmbKebun);
            this.Controls.Add(this.lblPengguna);
            this.Controls.Add(this.cmbPengguna);
            this.Controls.Add(this.lblTarif);
            this.Controls.Add(this.cmbTarif);
            this.Controls.Add(this.lblJenisBiaya);
            this.Controls.Add(this.cmbJenisBiaya);
            this.Controls.Add(this.lblTanggalPengeluaran);
            this.Controls.Add(this.dtpTanggalPengeluaran);
            this.Controls.Add(this.lblJumlah);
            this.Controls.Add(this.txtJumlah);
            this.Controls.Add(this.lblTotalBiaya);
            this.Controls.Add(this.txtTotalBiaya);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.btnBatal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.Name = "FormEntriPengeluaran";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form Entri - Data Pengeluaran";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblKebun;
        private System.Windows.Forms.ComboBox cmbKebun;
        private System.Windows.Forms.Label lblPengguna;
        private System.Windows.Forms.ComboBox cmbPengguna;
        private System.Windows.Forms.Label lblTarif;
        private System.Windows.Forms.ComboBox cmbTarif;
        private System.Windows.Forms.Label lblJenisBiaya;
        private System.Windows.Forms.ComboBox cmbJenisBiaya;
        private System.Windows.Forms.Label lblTanggalPengeluaran;
        private System.Windows.Forms.DateTimePicker dtpTanggalPengeluaran;
        private System.Windows.Forms.Label lblJumlah;
        private System.Windows.Forms.TextBox txtJumlah;
        private System.Windows.Forms.Label lblTotalBiaya;
        private System.Windows.Forms.TextBox txtTotalBiaya;
        private SawitApp.RoundedButton btnSimpan;
        private SawitApp.RoundedButton btnBatal;
    }
}
