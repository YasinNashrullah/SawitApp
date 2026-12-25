namespace SawitApp
{
    partial class FormEntriPanen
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
            this.lblTanggalPanen = new System.Windows.Forms.Label();
            this.dtpTanggalPanen = new System.Windows.Forms.DateTimePicker();
            this.lblTonase = new System.Windows.Forms.Label();
            this.txtTonase = new System.Windows.Forms.TextBox();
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
            this.lblJudul.Size = new System.Drawing.Size(166, 25);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Form Data Panen";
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
            this.cmbKebun.Margin = new System.Windows.Forms.Padding(2);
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
            this.cmbPengguna.Margin = new System.Windows.Forms.Padding(2);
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
            this.lblTarif.Size = new System.Drawing.Size(57, 13);
            this.lblTarif.TabIndex = 5;
            this.lblTarif.Text = "Tarif Sawit";
            // 
            // cmbTarif
            // 
            this.cmbTarif.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTarif.Location = new System.Drawing.Point(142, 121);
            this.cmbTarif.Margin = new System.Windows.Forms.Padding(2);
            this.cmbTarif.Name = "cmbTarif";
            this.cmbTarif.Size = new System.Drawing.Size(211, 21);
            this.cmbTarif.TabIndex = 6;
            // 
            // lblTanggalPanen
            // 
            this.lblTanggalPanen.AutoSize = true;
            this.lblTanggalPanen.Location = new System.Drawing.Point(22, 158);
            this.lblTanggalPanen.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTanggalPanen.Name = "lblTanggalPanen";
            this.lblTanggalPanen.Size = new System.Drawing.Size(80, 13);
            this.lblTanggalPanen.TabIndex = 7;
            this.lblTanggalPanen.Text = "Tanggal Panen";
            // 
            // dtpTanggalPanen
            // 
            this.dtpTanggalPanen.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTanggalPanen.Location = new System.Drawing.Point(142, 155);
            this.dtpTanggalPanen.Margin = new System.Windows.Forms.Padding(2);
            this.dtpTanggalPanen.Name = "dtpTanggalPanen";
            this.dtpTanggalPanen.Size = new System.Drawing.Size(211, 20);
            this.dtpTanggalPanen.TabIndex = 8;
            // 
            // lblTonase
            // 
            this.lblTonase.AutoSize = true;
            this.lblTonase.Location = new System.Drawing.Point(22, 192);
            this.lblTonase.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTonase.Name = "lblTonase";
            this.lblTonase.Size = new System.Drawing.Size(71, 13);
            this.lblTonase.TabIndex = 9;
            this.lblTonase.Text = "Tonase (Ton)";
            // 
            // txtTonase
            // 
            this.txtTonase.Location = new System.Drawing.Point(142, 189);
            this.txtTonase.Margin = new System.Windows.Forms.Padding(2);
            this.txtTonase.Name = "txtTonase";
            this.txtTonase.Size = new System.Drawing.Size(211, 20);
            this.txtTonase.TabIndex = 10;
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
            this.btnSimpan.Location = new System.Drawing.Point(142, 236);
            this.btnSimpan.Margin = new System.Windows.Forms.Padding(2);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Radius = 10;
            this.btnSimpan.Size = new System.Drawing.Size(75, 26);
            this.btnSimpan.TabIndex = 11;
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
            this.btnBatal.Location = new System.Drawing.Point(225, 236);
            this.btnBatal.Margin = new System.Windows.Forms.Padding(2);
            this.btnBatal.Name = "btnBatal";
            this.btnBatal.Radius = 10;
            this.btnBatal.Size = new System.Drawing.Size(75, 26);
            this.btnBatal.TabIndex = 12;
            this.btnBatal.Text = "Batal";
            this.btnBatal.UseVisualStyleBackColor = false;
            this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);
            // 
            // FormEntriPanen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(382, 284);
            this.Controls.Add(this.lblJudul);
            this.Controls.Add(this.lblKebun);
            this.Controls.Add(this.cmbKebun);
            this.Controls.Add(this.lblPengguna);
            this.Controls.Add(this.cmbPengguna);
            this.Controls.Add(this.lblTarif);
            this.Controls.Add(this.cmbTarif);
            this.Controls.Add(this.lblTanggalPanen);
            this.Controls.Add(this.dtpTanggalPanen);
            this.Controls.Add(this.lblTonase);
            this.Controls.Add(this.txtTonase);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.btnBatal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "FormEntriPanen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form Entri - Data Panen";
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
        private System.Windows.Forms.Label lblTanggalPanen;
        private System.Windows.Forms.DateTimePicker dtpTanggalPanen;
        private System.Windows.Forms.Label lblTonase;
        private System.Windows.Forms.TextBox txtTonase;
        private SawitApp.RoundedButton btnSimpan;
        private SawitApp.RoundedButton btnBatal;
    }
}
