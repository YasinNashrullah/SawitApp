namespace SawitApp
{
    partial class FormDaftar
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
            this.lblNama = new System.Windows.Forms.Label();
            this.txtNama = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblUlangi = new System.Windows.Forms.Label();
            this.txtUlangi = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.btnDaftar = new SawitApp.RoundedButton();
            this.btnBatal = new SawitApp.RoundedButton();
            this.SuspendLayout();
            // lblJudul
            this.lblJudul.Location = new System.Drawing.Point(0, 0);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(339, 44);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Daftar Akun Baru";
            this.lblJudul.BackColor = System.Drawing.Color.FromArgb(24, 61, 50);
            this.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblJudul.ForeColor = System.Drawing.Color.White;
            // lblNama
            this.lblNama.Location = new System.Drawing.Point(44, 56);
            this.lblNama.Name = "lblNama";
            this.lblNama.Size = new System.Drawing.Size(250, 16);
            this.lblNama.TabIndex = 1;
            this.lblNama.Text = "Nama Lengkap";
            // txtNama
            this.txtNama.Location = new System.Drawing.Point(44, 74);
            this.txtNama.Name = "txtNama";
            this.txtNama.Size = new System.Drawing.Size(250, 20);
            this.txtNama.TabIndex = 2;
            this.txtNama.MaxLength = 100;
            // lblUsername
            this.lblUsername.Location = new System.Drawing.Point(44, 102);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(250, 16);
            this.lblUsername.TabIndex = 3;
            this.lblUsername.Text = "Username";
            // txtUsername
            this.txtUsername.Location = new System.Drawing.Point(44, 120);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(250, 20);
            this.txtUsername.TabIndex = 4;
            this.txtUsername.MaxLength = 50;
            // lblPassword
            this.lblPassword.Location = new System.Drawing.Point(44, 148);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(250, 16);
            this.lblPassword.TabIndex = 5;
            this.lblPassword.Text = "Password (min. 6 karakter)";
            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(44, 166);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(250, 20);
            this.txtPassword.TabIndex = 6;
            this.txtPassword.MaxLength = 100;
            this.txtPassword.UseSystemPasswordChar = true;
            // lblUlangi
            this.lblUlangi.Location = new System.Drawing.Point(44, 194);
            this.lblUlangi.Name = "lblUlangi";
            this.lblUlangi.Size = new System.Drawing.Size(250, 16);
            this.lblUlangi.TabIndex = 7;
            this.lblUlangi.Text = "Ulangi Password";
            // txtUlangi
            this.txtUlangi.Location = new System.Drawing.Point(44, 212);
            this.txtUlangi.Name = "txtUlangi";
            this.txtUlangi.Size = new System.Drawing.Size(250, 20);
            this.txtUlangi.TabIndex = 8;
            this.txtUlangi.MaxLength = 100;
            this.txtUlangi.UseSystemPasswordChar = true;
            // lblRole
            this.lblRole.Location = new System.Drawing.Point(44, 240);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(250, 16);
            this.lblRole.TabIndex = 9;
            this.lblRole.Text = "Daftar sebagai";
            // cmbRole
            this.cmbRole.Location = new System.Drawing.Point(44, 258);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(250, 21);
            this.cmbRole.TabIndex = 10;
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // btnDaftar
            this.btnDaftar.Location = new System.Drawing.Point(44, 298);
            this.btnDaftar.Name = "btnDaftar";
            this.btnDaftar.Size = new System.Drawing.Size(250, 30);
            this.btnDaftar.TabIndex = 11;
            this.btnDaftar.Text = "Daftar";
            this.btnDaftar.BackColor = System.Drawing.Color.FromArgb(40, 92, 74);
            this.btnDaftar.ForeColor = System.Drawing.Color.White;
            this.btnDaftar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(32, 68, 58);
            this.btnDaftar.UseVisualStyleBackColor = false;
            this.btnDaftar.Click += new System.EventHandler(this.btnDaftar_Click);
            // btnBatal
            this.btnBatal.Location = new System.Drawing.Point(44, 336);
            this.btnBatal.Name = "btnBatal";
            this.btnBatal.Size = new System.Drawing.Size(250, 30);
            this.btnBatal.TabIndex = 12;
            this.btnBatal.Text = "Kembali ke Login";
            this.btnBatal.BackColor = System.Drawing.Color.FromArgb(214, 107, 107);
            this.btnBatal.ForeColor = System.Drawing.Color.White;
            this.btnBatal.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(185, 75, 75);
            this.btnBatal.UseVisualStyleBackColor = false;
            this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);
            // FormDaftar
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(247, 249, 247);
            this.ClientSize = new System.Drawing.Size(339, 378);
            this.Controls.Add(this.lblJudul);
            this.Controls.Add(this.lblNama);
            this.Controls.Add(this.txtNama);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblUlangi);
            this.Controls.Add(this.txtUlangi);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.btnDaftar);
            this.Controls.Add(this.btnBatal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FormDaftar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Daftar Akun";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblNama;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblUlangi;
        private System.Windows.Forms.TextBox txtUlangi;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private SawitApp.RoundedButton btnDaftar;
        private SawitApp.RoundedButton btnBatal;
    }
}
