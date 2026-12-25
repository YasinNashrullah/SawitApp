namespace SawitApp
{
    partial class FormLogin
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
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkLihat = new System.Windows.Forms.CheckBox();
            this.btnMasuk = new SawitApp.RoundedButton();
            this.btnDaftar = new SawitApp.RoundedButton();
            this.btnKeluar = new SawitApp.RoundedButton();
            this.SuspendLayout();
            // lblJudul
            this.lblJudul.Location = new System.Drawing.Point(0, 0);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(339, 44);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Login Kebun Sawit";
            this.lblJudul.BackColor = System.Drawing.Color.FromArgb(24, 61, 50);
            this.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblJudul.ForeColor = System.Drawing.Color.White;
            // lblUsername
            this.lblUsername.Location = new System.Drawing.Point(44, 64);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(250, 16);
            this.lblUsername.TabIndex = 1;
            this.lblUsername.Text = "Username";
            // txtUsername
            this.txtUsername.Location = new System.Drawing.Point(44, 82);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(250, 20);
            this.txtUsername.TabIndex = 2;
            this.txtUsername.MaxLength = 50;
            // lblPassword
            this.lblPassword.Location = new System.Drawing.Point(44, 112);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(250, 16);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Password";
            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(44, 130);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(250, 20);
            this.txtPassword.TabIndex = 4;
            this.txtPassword.UseSystemPasswordChar = true;
            // chkLihat
            this.chkLihat.Location = new System.Drawing.Point(44, 158);
            this.chkLihat.Name = "chkLihat";
            this.chkLihat.Size = new System.Drawing.Size(200, 18);
            this.chkLihat.TabIndex = 5;
            this.chkLihat.Text = "Tampilkan password";
            this.chkLihat.CheckedChanged += new System.EventHandler(this.chkLihat_CheckedChanged);
            // btnMasuk
            this.btnMasuk.Location = new System.Drawing.Point(44, 188);
            this.btnMasuk.Name = "btnMasuk";
            this.btnMasuk.Size = new System.Drawing.Size(250, 30);
            this.btnMasuk.TabIndex = 6;
            this.btnMasuk.Text = "Masuk";
            this.btnMasuk.BackColor = System.Drawing.Color.FromArgb(40, 92, 74);
            this.btnMasuk.ForeColor = System.Drawing.Color.White;
            this.btnMasuk.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(32, 68, 58);
            this.btnMasuk.UseVisualStyleBackColor = false;
            this.btnMasuk.Click += new System.EventHandler(this.btnMasuk_Click);
            // btnDaftar
            this.btnDaftar.Location = new System.Drawing.Point(44, 224);
            this.btnDaftar.Name = "btnDaftar";
            this.btnDaftar.Size = new System.Drawing.Size(250, 30);
            this.btnDaftar.TabIndex = 7;
            this.btnDaftar.Text = "Belum punya akun? Daftar";
            this.btnDaftar.BackColor = System.Drawing.Color.FromArgb(38, 58, 56);
            this.btnDaftar.ForeColor = System.Drawing.Color.White;
            this.btnDaftar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(24, 38, 37);
            this.btnDaftar.UseVisualStyleBackColor = false;
            this.btnDaftar.Click += new System.EventHandler(this.btnDaftar_Click);
            // btnKeluar
            this.btnKeluar.Location = new System.Drawing.Point(44, 260);
            this.btnKeluar.Name = "btnKeluar";
            this.btnKeluar.Size = new System.Drawing.Size(250, 30);
            this.btnKeluar.TabIndex = 8;
            this.btnKeluar.Text = "Keluar";
            this.btnKeluar.BackColor = System.Drawing.Color.FromArgb(214, 107, 107);
            this.btnKeluar.ForeColor = System.Drawing.Color.White;
            this.btnKeluar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(185, 75, 75);
            this.btnKeluar.UseVisualStyleBackColor = false;
            this.btnKeluar.Click += new System.EventHandler(this.btnKeluar_Click);
            // FormLogin
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(247, 249, 247);
            this.ClientSize = new System.Drawing.Size(339, 300);
            this.Controls.Add(this.lblJudul);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.chkLihat);
            this.Controls.Add(this.btnMasuk);
            this.Controls.Add(this.btnDaftar);
            this.Controls.Add(this.btnKeluar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FormLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkLihat;
        private SawitApp.RoundedButton btnMasuk;
        private SawitApp.RoundedButton btnDaftar;
        private SawitApp.RoundedButton btnKeluar;
    }
}
