namespace Schatjagers
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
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
            pnlMap = new Panel();
            pnlCard = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            btnTabLogin = new Button();
            btnTabRegister = new Button();
            pnlTabIndicator = new Panel();
            pnlLogin = new Panel();
            lblLoginUser = new Label();
            pnlLoginUser = new Panel();
            txtLoginUser = new TextBox();
            lblLoginPass = new Label();
            pnlLoginPass = new Panel();
            txtLoginPass = new TextBox();
            btnLogin = new Button();
            lblLoginError = new Label();
            pnlRegister = new Panel();
            lblRegUser = new Label();
            pnlRegUser = new Panel();
            txtRegUser = new TextBox();
            lblRegEmail = new Label();
            pnlRegEmail = new Panel();
            txtRegEmail = new TextBox();
            lblRegPass = new Label();
            pnlRegPass = new Panel();
            txtRegPass = new TextBox();
            lblRegConfirm = new Label();
            pnlRegConfirm = new Panel();
            txtRegConfirm = new TextBox();
            btnRegister = new Button();
            lblRegisterError = new Label();
            pnlCard.SuspendLayout();
            pnlLogin.SuspendLayout();
            pnlLoginUser.SuspendLayout();
            pnlLoginPass.SuspendLayout();
            pnlRegister.SuspendLayout();
            pnlRegUser.SuspendLayout();
            pnlRegEmail.SuspendLayout();
            pnlRegPass.SuspendLayout();
            pnlRegConfirm.SuspendLayout();
            SuspendLayout();
            //
            // pnlMap
            //
            pnlMap.Dock = DockStyle.Left;
            pnlMap.Location = new Point(0, 0);
            pnlMap.Name = "pnlMap";
            pnlMap.Size = new Size(420, 600);
            pnlMap.TabIndex = 0;
            pnlMap.Paint += pnlMap_Paint;
            //
            // pnlCard
            //
            pnlCard.BackColor = Color.FromArgb(36, 28, 22);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblSubtitle);
            pnlCard.Controls.Add(btnTabLogin);
            pnlCard.Controls.Add(btnTabRegister);
            pnlCard.Controls.Add(pnlTabIndicator);
            pnlCard.Controls.Add(pnlLogin);
            pnlCard.Controls.Add(pnlRegister);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Location = new Point(420, 0);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(480, 600);
            pnlCard.TabIndex = 1;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Georgia", 26F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(222, 184, 65);
            lblTitle.Location = new Point(46, 36);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Schatjagers";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Georgia", 10.5F, FontStyle.Italic);
            lblSubtitle.ForeColor = Color.FromArgb(186, 166, 128);
            lblSubtitle.Location = new Point(50, 86);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Log in en begin aan je zoektocht naar het goud.";
            //
            // btnTabLogin
            //
            btnTabLogin.Cursor = Cursors.Hand;
            btnTabLogin.FlatAppearance.BorderSize = 0;
            btnTabLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(36, 28, 22);
            btnTabLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 38, 30);
            btnTabLogin.FlatStyle = FlatStyle.Flat;
            btnTabLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnTabLogin.ForeColor = Color.FromArgb(222, 184, 65);
            btnTabLogin.Location = new Point(50, 124);
            btnTabLogin.Name = "btnTabLogin";
            btnTabLogin.Size = new Size(120, 34);
            btnTabLogin.TabStop = false;
            btnTabLogin.Text = "Inloggen";
            btnTabLogin.UseVisualStyleBackColor = false;
            btnTabLogin.Click += btnTabLogin_Click;
            //
            // btnTabRegister
            //
            btnTabRegister.Cursor = Cursors.Hand;
            btnTabRegister.FlatAppearance.BorderSize = 0;
            btnTabRegister.FlatAppearance.MouseDownBackColor = Color.FromArgb(36, 28, 22);
            btnTabRegister.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 38, 30);
            btnTabRegister.FlatStyle = FlatStyle.Flat;
            btnTabRegister.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnTabRegister.ForeColor = Color.FromArgb(150, 132, 100);
            btnTabRegister.Location = new Point(176, 124);
            btnTabRegister.Name = "btnTabRegister";
            btnTabRegister.Size = new Size(130, 34);
            btnTabRegister.TabStop = false;
            btnTabRegister.Text = "Registreren";
            btnTabRegister.UseVisualStyleBackColor = false;
            btnTabRegister.Click += btnTabRegister_Click;
            //
            // pnlTabIndicator
            //
            pnlTabIndicator.BackColor = Color.FromArgb(222, 184, 65);
            pnlTabIndicator.Location = new Point(50, 158);
            pnlTabIndicator.Name = "pnlTabIndicator";
            pnlTabIndicator.Size = new Size(120, 3);
            //
            // pnlLogin
            //
            pnlLogin.Controls.Add(lblLoginUser);
            pnlLogin.Controls.Add(pnlLoginUser);
            pnlLogin.Controls.Add(lblLoginPass);
            pnlLogin.Controls.Add(pnlLoginPass);
            pnlLogin.Controls.Add(btnLogin);
            pnlLogin.Controls.Add(lblLoginError);
            pnlLogin.Location = new Point(50, 184);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(380, 380);
            pnlLogin.TabIndex = 0;
            //
            // lblLoginUser
            //
            lblLoginUser.AutoSize = true;
            lblLoginUser.Font = new Font("Segoe UI", 9.5F);
            lblLoginUser.ForeColor = Color.FromArgb(186, 166, 128);
            lblLoginUser.Location = new Point(0, 0);
            lblLoginUser.Name = "lblLoginUser";
            lblLoginUser.Text = "Gebruikersnaam of e-mail";
            //
            // pnlLoginUser
            //
            pnlLoginUser.BackColor = Color.FromArgb(54, 43, 34);
            pnlLoginUser.Controls.Add(txtLoginUser);
            pnlLoginUser.Location = new Point(0, 22);
            pnlLoginUser.Name = "pnlLoginUser";
            pnlLoginUser.Size = new Size(380, 38);
            pnlLoginUser.TabIndex = 0;
            //
            // txtLoginUser
            //
            txtLoginUser.BackColor = Color.FromArgb(54, 43, 34);
            txtLoginUser.BorderStyle = BorderStyle.None;
            txtLoginUser.Font = new Font("Segoe UI", 11F);
            txtLoginUser.ForeColor = Color.FromArgb(240, 228, 200);
            txtLoginUser.Location = new Point(12, 9);
            txtLoginUser.Name = "txtLoginUser";
            txtLoginUser.Size = new Size(356, 20);
            txtLoginUser.TabIndex = 0;
            //
            // lblLoginPass
            //
            lblLoginPass.AutoSize = true;
            lblLoginPass.Font = new Font("Segoe UI", 9.5F);
            lblLoginPass.ForeColor = Color.FromArgb(186, 166, 128);
            lblLoginPass.Location = new Point(0, 74);
            lblLoginPass.Name = "lblLoginPass";
            lblLoginPass.Text = "Wachtwoord";
            //
            // pnlLoginPass
            //
            pnlLoginPass.BackColor = Color.FromArgb(54, 43, 34);
            pnlLoginPass.Controls.Add(txtLoginPass);
            pnlLoginPass.Location = new Point(0, 96);
            pnlLoginPass.Name = "pnlLoginPass";
            pnlLoginPass.Size = new Size(380, 38);
            pnlLoginPass.TabIndex = 1;
            //
            // txtLoginPass
            //
            txtLoginPass.BackColor = Color.FromArgb(54, 43, 34);
            txtLoginPass.BorderStyle = BorderStyle.None;
            txtLoginPass.Font = new Font("Segoe UI", 11F);
            txtLoginPass.ForeColor = Color.FromArgb(240, 228, 200);
            txtLoginPass.Location = new Point(12, 9);
            txtLoginPass.Name = "txtLoginPass";
            txtLoginPass.Size = new Size(356, 20);
            txtLoginPass.TabIndex = 0;
            txtLoginPass.UseSystemPasswordChar = true;
            //
            // btnLogin
            //
            btnLogin.BackColor = Color.FromArgb(222, 184, 65);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(184, 148, 40);
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 202, 92);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Georgia", 12F, FontStyle.Bold);
            btnLogin.ForeColor = Color.FromArgb(36, 28, 22);
            btnLogin.Location = new Point(0, 162);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(380, 46);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Ga op schattenjacht";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            //
            // lblLoginError
            //
            lblLoginError.Font = new Font("Segoe UI", 9.5F);
            lblLoginError.ForeColor = Color.FromArgb(232, 110, 85);
            lblLoginError.Location = new Point(0, 218);
            lblLoginError.Name = "lblLoginError";
            lblLoginError.Size = new Size(380, 60);
            //
            // pnlRegister
            //
            pnlRegister.Controls.Add(lblRegUser);
            pnlRegister.Controls.Add(pnlRegUser);
            pnlRegister.Controls.Add(lblRegEmail);
            pnlRegister.Controls.Add(pnlRegEmail);
            pnlRegister.Controls.Add(lblRegPass);
            pnlRegister.Controls.Add(pnlRegPass);
            pnlRegister.Controls.Add(lblRegConfirm);
            pnlRegister.Controls.Add(pnlRegConfirm);
            pnlRegister.Controls.Add(btnRegister);
            pnlRegister.Controls.Add(lblRegisterError);
            pnlRegister.Location = new Point(50, 184);
            pnlRegister.Name = "pnlRegister";
            pnlRegister.Size = new Size(380, 400);
            pnlRegister.TabIndex = 1;
            pnlRegister.Visible = false;
            //
            // lblRegUser
            //
            lblRegUser.AutoSize = true;
            lblRegUser.Font = new Font("Segoe UI", 9.5F);
            lblRegUser.ForeColor = Color.FromArgb(186, 166, 128);
            lblRegUser.Location = new Point(0, 0);
            lblRegUser.Name = "lblRegUser";
            lblRegUser.Text = "Gebruikersnaam";
            //
            // pnlRegUser
            //
            pnlRegUser.BackColor = Color.FromArgb(54, 43, 34);
            pnlRegUser.Controls.Add(txtRegUser);
            pnlRegUser.Location = new Point(0, 22);
            pnlRegUser.Name = "pnlRegUser";
            pnlRegUser.Size = new Size(380, 38);
            pnlRegUser.TabIndex = 0;
            //
            // txtRegUser
            //
            txtRegUser.BackColor = Color.FromArgb(54, 43, 34);
            txtRegUser.BorderStyle = BorderStyle.None;
            txtRegUser.Font = new Font("Segoe UI", 11F);
            txtRegUser.ForeColor = Color.FromArgb(240, 228, 200);
            txtRegUser.Location = new Point(12, 9);
            txtRegUser.MaxLength = 50;
            txtRegUser.Name = "txtRegUser";
            txtRegUser.Size = new Size(356, 20);
            txtRegUser.TabIndex = 0;
            //
            // lblRegEmail
            //
            lblRegEmail.AutoSize = true;
            lblRegEmail.Font = new Font("Segoe UI", 9.5F);
            lblRegEmail.ForeColor = Color.FromArgb(186, 166, 128);
            lblRegEmail.Location = new Point(0, 70);
            lblRegEmail.Name = "lblRegEmail";
            lblRegEmail.Text = "E-mail";
            //
            // pnlRegEmail
            //
            pnlRegEmail.BackColor = Color.FromArgb(54, 43, 34);
            pnlRegEmail.Controls.Add(txtRegEmail);
            pnlRegEmail.Location = new Point(0, 92);
            pnlRegEmail.Name = "pnlRegEmail";
            pnlRegEmail.Size = new Size(380, 38);
            pnlRegEmail.TabIndex = 1;
            //
            // txtRegEmail
            //
            txtRegEmail.BackColor = Color.FromArgb(54, 43, 34);
            txtRegEmail.BorderStyle = BorderStyle.None;
            txtRegEmail.Font = new Font("Segoe UI", 11F);
            txtRegEmail.ForeColor = Color.FromArgb(240, 228, 200);
            txtRegEmail.Location = new Point(12, 9);
            txtRegEmail.MaxLength = 255;
            txtRegEmail.Name = "txtRegEmail";
            txtRegEmail.Size = new Size(356, 20);
            txtRegEmail.TabIndex = 0;
            //
            // lblRegPass
            //
            lblRegPass.AutoSize = true;
            lblRegPass.Font = new Font("Segoe UI", 9.5F);
            lblRegPass.ForeColor = Color.FromArgb(186, 166, 128);
            lblRegPass.Location = new Point(0, 140);
            lblRegPass.Name = "lblRegPass";
            lblRegPass.Text = "Wachtwoord (minstens 6 tekens)";
            //
            // pnlRegPass
            //
            pnlRegPass.BackColor = Color.FromArgb(54, 43, 34);
            pnlRegPass.Controls.Add(txtRegPass);
            pnlRegPass.Location = new Point(0, 162);
            pnlRegPass.Name = "pnlRegPass";
            pnlRegPass.Size = new Size(380, 38);
            pnlRegPass.TabIndex = 2;
            //
            // txtRegPass
            //
            txtRegPass.BackColor = Color.FromArgb(54, 43, 34);
            txtRegPass.BorderStyle = BorderStyle.None;
            txtRegPass.Font = new Font("Segoe UI", 11F);
            txtRegPass.ForeColor = Color.FromArgb(240, 228, 200);
            txtRegPass.Location = new Point(12, 9);
            txtRegPass.Name = "txtRegPass";
            txtRegPass.Size = new Size(356, 20);
            txtRegPass.TabIndex = 0;
            txtRegPass.UseSystemPasswordChar = true;
            //
            // lblRegConfirm
            //
            lblRegConfirm.AutoSize = true;
            lblRegConfirm.Font = new Font("Segoe UI", 9.5F);
            lblRegConfirm.ForeColor = Color.FromArgb(186, 166, 128);
            lblRegConfirm.Location = new Point(0, 210);
            lblRegConfirm.Name = "lblRegConfirm";
            lblRegConfirm.Text = "Herhaal wachtwoord";
            //
            // pnlRegConfirm
            //
            pnlRegConfirm.BackColor = Color.FromArgb(54, 43, 34);
            pnlRegConfirm.Controls.Add(txtRegConfirm);
            pnlRegConfirm.Location = new Point(0, 232);
            pnlRegConfirm.Name = "pnlRegConfirm";
            pnlRegConfirm.Size = new Size(380, 38);
            pnlRegConfirm.TabIndex = 3;
            //
            // txtRegConfirm
            //
            txtRegConfirm.BackColor = Color.FromArgb(54, 43, 34);
            txtRegConfirm.BorderStyle = BorderStyle.None;
            txtRegConfirm.Font = new Font("Segoe UI", 11F);
            txtRegConfirm.ForeColor = Color.FromArgb(240, 228, 200);
            txtRegConfirm.Location = new Point(12, 9);
            txtRegConfirm.Name = "txtRegConfirm";
            txtRegConfirm.Size = new Size(356, 20);
            txtRegConfirm.TabIndex = 0;
            txtRegConfirm.UseSystemPasswordChar = true;
            //
            // btnRegister
            //
            btnRegister.BackColor = Color.FromArgb(222, 184, 65);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatAppearance.MouseDownBackColor = Color.FromArgb(184, 148, 40);
            btnRegister.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 202, 92);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Georgia", 12F, FontStyle.Bold);
            btnRegister.ForeColor = Color.FromArgb(36, 28, 22);
            btnRegister.Location = new Point(0, 292);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(380, 46);
            btnRegister.TabIndex = 4;
            btnRegister.Text = "Maak uw account aan";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            //
            // lblRegisterError
            //
            lblRegisterError.Font = new Font("Segoe UI", 9.5F);
            lblRegisterError.ForeColor = Color.FromArgb(232, 110, 85);
            lblRegisterError.Location = new Point(0, 344);
            lblRegisterError.Name = "lblRegisterError";
            lblRegisterError.Size = new Size(380, 50);
            //
            // LoginForm
            //
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(36, 28, 22);
            ClientSize = new Size(900, 600);
            Controls.Add(pnlCard);
            Controls.Add(pnlMap);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Schatjagers";
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            pnlLoginUser.ResumeLayout(false);
            pnlLoginUser.PerformLayout();
            pnlLoginPass.ResumeLayout(false);
            pnlLoginPass.PerformLayout();
            pnlRegister.ResumeLayout(false);
            pnlRegister.PerformLayout();
            pnlRegUser.ResumeLayout(false);
            pnlRegUser.PerformLayout();
            pnlRegEmail.ResumeLayout(false);
            pnlRegEmail.PerformLayout();
            pnlRegPass.ResumeLayout(false);
            pnlRegPass.PerformLayout();
            pnlRegConfirm.ResumeLayout(false);
            pnlRegConfirm.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMap;
        private Panel pnlCard;
        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnTabLogin;
        private Button btnTabRegister;
        private Panel pnlTabIndicator;
        private Panel pnlLogin;
        private Label lblLoginUser;
        private Panel pnlLoginUser;
        private TextBox txtLoginUser;
        private Label lblLoginPass;
        private Panel pnlLoginPass;
        private TextBox txtLoginPass;
        private Button btnLogin;
        private Label lblLoginError;
        private Panel pnlRegister;
        private Label lblRegUser;
        private Panel pnlRegUser;
        private TextBox txtRegUser;
        private Label lblRegEmail;
        private Panel pnlRegEmail;
        private TextBox txtRegEmail;
        private Label lblRegPass;
        private Panel pnlRegPass;
        private TextBox txtRegPass;
        private Label lblRegConfirm;
        private Panel pnlRegConfirm;
        private TextBox txtRegConfirm;
        private Button btnRegister;
        private Label lblRegisterError;
    }
}
