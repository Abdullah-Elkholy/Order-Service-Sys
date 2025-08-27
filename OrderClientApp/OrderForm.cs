using System.ComponentModel;
using System.Net.Http.Json;
using Microsoft.AspNetCore.SignalR.Client;
using OrderService.Models;
namespace OrderService
{
    public partial class OrderForm : Form
    {
        private readonly HttpClient _httpClient = new();
        private HubConnection connection;
        // for rabbitMQ dataGridView
        private BindingList<MessageModel> messages = new();
        public OrderForm()
        {
            InitializeComponent();
            this.Load += async (s, e) => await OrderForm_LoadAsync(s, e);
        }

        private async void BtnSubmitOrder_Click(object sender, EventArgs e)
        {
            lblStatus.ForeColor = Color.Red;
            lblStatus.Text = "";

            // Validation
            string productName = txtProductName.Text.Trim();
            //string quantity = txtQuantity.Text.Trim();
            if (string.IsNullOrEmpty(productName))
            {
                lblStatus.Text = "Item Name is required.";
                return;
            }

            if (!int.TryParse(txtQuantity.Text.Trim(), out int quantity) || quantity <= 0)
            {
                lblStatus.Text = "Quantity must be a positive number.";
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price) || price <= 0)
            {
                lblStatus.Text = "Price must be a positive number.";
                return;
            }

            var confirm = MessageBox.Show(
                $"Submit this order?\n\nProduct: {productName}\nQuantity: {quantity}\nPrice: {price:C}",
                "Confirm Order",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes) return;

            var order = new Order
            {
                ProductName = productName,
                Quantity = quantity,
                Price = price
            };

            try
            {
                var response = await _httpClient.PostAsJsonAsync("https://localhost:7269/api/order/submit", order);
                if (response.IsSuccessStatusCode)
                {
                    lblStatus.ForeColor = Color.Green;
                    lblStatus.Text = "✅ Order submitted successfully.";

                    BtnViewOrders_Click(this, EventArgs.Empty);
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

        public async void BtnViewOrders_Click(object sender, EventArgs e)
        {
            try
            {
                var response = await _httpClient.GetAsync("https://localhost:7269/api/Order/OrdersList");
                if (response.IsSuccessStatusCode)
                {
                    var orders = await response.Content.ReadFromJsonAsync<List<Order>>();
                    dgvOrders.DataSource = orders;
                }
                else
                {
                    MessageBox.Show("Failed to fetch orders.", "Error", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Exception: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async Task OrderForm_LoadAsync(object sender, EventArgs e)
        {
            lblStatus.Text = "";

            // Bind the DataGridView to the BindingList
            dgvSignalR.DataSource = messages;
            if
                (
                dgvSignalR.Columns["SubmittedOrder"].HeaderText != "Order Message"
                && dgvSignalR.Columns["SubmittedOrder"] != null
                )
            {
                dgvSignalR.Columns["SubmittedOrder"].HeaderText = "Order Message";
                dgvSignalR.Columns["SubmittedOrder"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            //bool IsMessageSent = false;
            connection = new HubConnectionBuilder()
                .WithUrl("https://localhost:7285/rabbitMQHub")
                .Build();

            connection.On<string>("ReceiveMessage", (message) =>
            {
                Invoke(new Action(() =>
                {
                    messages.Add(new MessageModel { SubmittedOrder = message });
                }));
            });

            await connection.StartAsync();
        }
        private void lblStatus_Click(object sender, EventArgs e)
        {

        }

        private void dvgSignalR_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void OrderForm_Load(object sender, EventArgs e)
        {

        }
        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
