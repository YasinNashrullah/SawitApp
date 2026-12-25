namespace SawitApp
{
    partial class FormEntriTarif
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
            this.lblNamaTarif = new System.Windows.Forms.Label();
            this.txtNamaTarif = new System.Windows.Forms.TextBox();
            this.lblKategori = new System.Windows.Forms.Label();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.lblNominal = new System.Windows.Forms.Label();
            this.txtNominal = new System.Windows.Forms.TextBox();
            this.lblSatuan = new System.Windows.Forms.Label();
            this.cmbSatuan = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.chkStatus = new System.Windows.Forms.CheckBox();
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
            this.lblJudul.Size = new System.Drawing.Size(149, 25);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Form Data Tarif";
            // 
            // lblNamaTarif
            // 
            this.lblNamaTarif.AutoSize = true;
            this.lblNamaTarif.Location = new System.Drawing.Point(22, 55);
            this.lblNamaTarif.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNamaTarif.Name = "lblNamaTarif";
            this.lblNamaTarif.Size = new System.Drawing.Size(59, 13);
            this.lblNamaTarif.TabIndex = 1;
            this.lblNamaTarif.Text = "Nama Tarif";
            // 
            // txtNamaTarif
            // 
            this.txtNamaTarif.Location = new System.Drawing.Point(142, 53);
            this.txtNamaTarif.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtNamaTarif.Name = "txtNamaTarif";
            this.txtNamaTarif.Size = new System.Drawing.Size(211, 20);
            this.txtNamaTarif.TabIndex = 2;
            // 
            // lblKategori
            // 
            this.lblKategori.AutoSize = true;
            this.lblKategori.Location = new System.Drawing.Point(22, 89);
            this.lblKategori.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(46, 13);
            this.lblKategori.TabIndex = 3;
            this.lblKategori.Text = "Kategori";
            // 
            // cmbKategori
            // 
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.Location = new System.Drawing.Point(142, 87);
            this.cmbKategori.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(211, 21);
            this.cmbKategori.TabIndex = 4;
            // 
            // lblNominal
            // 
            this.lblNominal.AutoSize = true;
            this.lblNominal.Location = new System.Drawing.Point(22, 124);
            this.lblNominal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNominal.Name = "lblNominal";
            this.lblNominal.Size = new System.Drawing.Size(68, 13);
            this.lblNominal.TabIndex = 5;
            this.lblNominal.Text = "Nominal (Rp)";
            // 
            // txtNominal
            // 
            this.txtNominal.Location = new System.Drawing.Point(142, 121);
            this.txtNominal.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtNominal.Name = "txtNominal";
            this.txtNominal.Size = new System.Drawing.Size(211, 20);
            this.txtNominal.TabIndex = 6;
            // 
            // lblSatuan
            // 
            this.lblSatuan.AutoSize = true;
            this.lblSatuan.Location = new System.Drawing.Point(22, 158);
            this.lblSatuan.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSatuan.Name = "lblSatuan";
            this.lblSatuan.Size = new System.Drawing.Size(41, 13);
            this.lblSatuan.TabIndex = 7;
            this.lblSatuan.Text = "Satuan";
            // 
            // cmbSatuan
            // 
            this.cmbSatuan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSatuan.Location = new System.Drawing.Point(142, 155);
            this.cmbSatuan.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbSatuan.Name = "cmbSatuan";
            this.cmbSatuan.Size = new System.Drawing.Size(211, 21);
            this.cmbSatuan.TabIndex = 8;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(22, 192);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(61, 13);
            this.lblStatus.TabIndex = 9;
            this.lblStatus.Text = "Status Aktif";
            // 
            // chkStatus
            // 
            this.chkStatus.AutoSize = true;
            this.chkStatus.Checked = true;
            this.chkStatus.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkStatus.Location = new System.Drawing.Point(142, 189);
            this.chkStatus.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkStatus.Name = "chkStatus";
            this.chkStatus.Size = new System.Drawing.Size(47, 17);
            this.chkStatus.TabIndex = 10;
            this.chkStatus.Text = "Aktif";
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
            this.btnSimpan.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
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
            this.btnBatal.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnBatal.Name = "btnBatal";
            this.btnBatal.Radius = 10;
            this.btnBatal.Size = new System.Drawing.Size(75, 26);
            this.btnBatal.TabIndex = 12;
            this.btnBatal.Text = "Batal";
            this.btnBatal.UseVisualStyleBackColor = false;
            this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);
            // 
            // FormEntriTarif
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(382, 284);
            this.Controls.Add(this.lblJudul);
            this.Controls.Add(this.lblNamaTarif);
            this.Controls.Add(this.txtNamaTarif);
            this.Controls.Add(this.lblKategori);
            this.Controls.Add(this.cmbKategori);
            this.Controls.Add(this.lblNominal);
            this.Controls.Add(this.txtNominal);
            this.Controls.Add(this.lblSatuan);
            this.Controls.Add(this.cmbSatuan);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.chkStatus);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.btnBatal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.Name = "FormEntriTarif";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form Entri - Data Tarif";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblNamaTarif;
        private System.Windows.Forms.TextBox txtNamaTarif;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Label lblNominal;
        private System.Windows.Forms.TextBox txtNominal;
        private System.Windows.Forms.Label lblSatuan;
        private System.Windows.Forms.ComboBox cmbSatuan;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.CheckBox chkStatus;
        private SawitApp.RoundedButton btnSimpan;
        private SawitApp.RoundedButton btnBatal;
    }
}
