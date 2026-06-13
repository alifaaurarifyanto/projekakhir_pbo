namespace projekakhir_pbo
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblUser;
        private Label lblPass;

        private void InitializeComponent()
        {
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.lblUser = new Label();
            this.lblPass = new Label();

            // Username Label
            this.lblUser.Text = "Username:";
            this.lblUser.Location = new System.Drawing.Point(30, 30);

            // Username TextBox
            this.txtUsername.Location = new System.Drawing.Point(120, 30);
            this.txtUsername.Width = 200;

            // Password Label
            this.lblPass.Text = "Password:";
            this.lblPass.Location = new System.Drawing.Point(30, 70);

            // Password TextBox
            this.txtPassword.Location = new System.Drawing.Point(120, 70);
            this.txtPassword.Width = 200;
            this.txtPassword.PasswordChar = '*';

            // Login Button
            this.btnLogin.Text = "Login";
            this.btnLogin.Location = new System.Drawing.Point(120, 110);
            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);

            // Form
            this.ClientSize = new System.Drawing.Size(400, 200);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPass);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Text = "Login";
        }
    }
}
