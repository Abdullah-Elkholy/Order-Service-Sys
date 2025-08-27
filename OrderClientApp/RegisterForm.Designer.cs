namespace OrderClientApp
{
    partial class RegisterForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();
            lblRole = new Label();
            comboBoxRole = new ComboBox();
            btnRegister = new Button();
            lblHaveAccount = new Label();
            btnLoginForm = new Button();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(58, 31);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(63, 15);
            lblUsername.Text = "Username:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(58, 49);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(212, 23);
            txtUsername.TabIndex = 0;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(58, 75);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(60, 15);
            lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(58, 93);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(212, 23);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Location = new Point(58, 119);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(107, 15);
            lblConfirmPassword.Text = "Confirm Password:";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(58, 137);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(212, 23);
            txtConfirmPassword.TabIndex = 2;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new Point(57, 165);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(33, 15);
            lblRole.Text = "Role:";
            // 
            // comboBoxRole
            // 
            comboBoxRole.FormattingEnabled = true;
            comboBoxRole.Items.AddRange(new object[] { "User", "Admin" });
            comboBoxRole.Location = new Point(58, 183);
            comboBoxRole.Name = "comboBoxRole";
            comboBoxRole.Size = new Size(104, 23);
            comboBoxRole.TabIndex = 3;
            comboBoxRole.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxRole.SelectedIndexChanged += comboBoxRole_SelectedIndexChanged;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(58, 215);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(212, 25);
            btnRegister.TabIndex = 4;
            btnRegister.Text = "Register";
            btnRegister.Click += btnRegister_ClickAsync;
            // 
            // lblHaveAccount
            // 
            lblHaveAccount.AutoSize = true;
            lblHaveAccount.Location = new Point(58, 250);
            lblHaveAccount.Name = "lblHaveAccount";
            lblHaveAccount.Size = new Size(142, 15);
            lblHaveAccount.Text = "Already have an account?";
            // 
            // btnLoginForm
            // 
            btnLoginForm.Location = new Point(206, 246);
            btnLoginForm.Name = "btnLoginForm";
            btnLoginForm.Size = new Size(64, 23);
            btnLoginForm.Text = "Login";
            btnLoginForm.UseVisualStyleBackColor = true;
            btnLoginForm.Click += BtnLoginForm_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(62, 279);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 15);
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(333, 314);
            Controls.Add(lblStatus);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblConfirmPassword);
            Controls.Add(txtConfirmPassword);
            Controls.Add(lblRole);
            Controls.Add(comboBoxRole);
            Controls.Add(btnRegister);
            Controls.Add(lblHaveAccount);
            Controls.Add(btnLoginForm);
            Name = "RegisterForm";
            Text = "RegisterForm";
            Load += RegisterForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLoginForm;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnRegister;
        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;
        private Label lblHaveAccount;
        private Label lblStatus;
        private ComboBox comboBoxRole;
        private Label lblRole;
    }
}