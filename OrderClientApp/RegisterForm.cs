using OrderService;
using OrderService.Models;
using OrderService.Models.DTOs;

namespace OrderClientApp
{
    public partial class RegisterForm : Form
    {
        private readonly HttpClient _httpClient = new();
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            // Populate the comboBoxRole with available roles from User.UserRole enum
            comboBoxRole.DataSource = Enum.GetValues(typeof(User.UserRole));
            comboBoxRole.SelectedItem = User.UserRole.User; // Default selection as User not admin
        }
        private void BtnLoginForm_Click(object sender, EventArgs e)
        {
            this.Hide();
            var loginForm = new LoginForm();
            loginForm.Show();
        }

        private async void btnRegister_ClickAsync(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            lblStatus.ForeColor = Color.Red;
            lblStatus.Text = "";

            if (string.IsNullOrEmpty(username))
            {
                lblStatus.Text = "Username is required.";
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                lblStatus.Text = "Enter a valid password";
                return;
            }
            if (password.Length < 8)
            {
                lblStatus.Text = "Password must be 8 characters atleast";
                return;
            }
            if (password != confirmPassword)
            {
                lblStatus.Text = "Passwords do not match.";
                return;
            }

            // Get selected role from comboBoxRole
            var selectedRole = (User.UserRole)comboBoxRole.SelectedItem;

            var user = new RegisterDto
            {
                Username = username,
                Password = password,
                Role = selectedRole
            };
            try
            {
                var response = await _httpClient.PostAsJsonAsync("https://localhost:7269/api/auth/register", user);
                if (response.IsSuccessStatusCode)
                {
                    lblStatus.ForeColor = Color.Green;
                    lblStatus.Text = "✅ Registration done successfully! You can now login";

                    //this.Hide();
                    //var loginForm = new LoginForm();
                    //loginForm.Show();
                    //return;
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    lblStatus.ForeColor = Color.Red;
                    lblStatus.Text = $"❌ Error: {response.StatusCode}\nDetails: {error}";
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Exception: {ex.Message}";
            }
        }
        private void comboBoxRole_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}
