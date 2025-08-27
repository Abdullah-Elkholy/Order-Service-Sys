using OrderClientApp;
using OrderService.Models.DTOs;

namespace OrderService
{
    public partial class LoginForm : Form
    {
        private readonly HttpClient _httpClient = new();
        public LoginForm()
        {
            InitializeComponent();
        }

        private async void btnLogin_ClickAsync(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            //if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            //{
            //    this.Hide();
            //    OrderForm orderForm = new OrderForm();
            //    orderForm.Show();
            //    //BtnViewOrders_Click(this, EventArgs.Empty);
            //}
            //else
            //{
            //    lblMessage.Text = "Username and password required.";
            //}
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
            var user = new LoginDto
            {
                Username = username,
                Password = password,
            };
            try
            {
                var response = await _httpClient.PostAsJsonAsync("https://localhost:7269/api/auth/login", user);
                if (response.IsSuccessStatusCode)
                {
                    lblStatus.ForeColor = Color.Green;
                    lblStatus.Text = "✅ Login done successfully.";
                    this.Hide();
                    OrderForm orderForm = new OrderForm();
                    orderForm.Show();

                    //orderForm.BtnViewOrders_Click(this, EventArgs.Empty);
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
        private void registerBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            var registerForm = new RegisterForm();
            registerForm.Show();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
