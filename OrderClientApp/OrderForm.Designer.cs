
using System.Windows.Forms;

namespace OrderService
{
    partial class OrderForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblProductName;
        private TextBox txtProductName;
        private Label lblQuantity;
        private TextBox txtQuantity;
        private Label lblPrice;
        private TextBox txtPrice;
        private Button btnSubmitOrder;
        private Button btnViewOrders;
        private Label lblStatus;
        private DataGridView dgvOrders;
        private DataGridView dgvSignalR;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblProductName = new Label();
            txtProductName = new TextBox();
            lblQuantity = new Label();
            txtQuantity = new TextBox();
            lblPrice = new Label();
            txtPrice = new TextBox();
            btnSubmitOrder = new Button();
            btnViewOrders = new Button();
            lblStatus = new Label();
            dgvOrders = new DataGridView();
            dgvSignalR = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSignalR).BeginInit();
            SuspendLayout();
            // 
            // lblProductName
            // 
            lblProductName.Location = new Point(30, 20);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(100, 23);
            lblProductName.TabIndex = 0;
            lblProductName.Text = "Product Name:";
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(140, 20);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(250, 23);
            txtProductName.TabIndex = 0;
            // 
            // lblQuantity
            // 
            lblQuantity.Location = new Point(30, 60);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(100, 23);
            lblQuantity.TabIndex = 1;
            lblQuantity.Text = "Quantity:";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(140, 60);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(250, 23);
            txtQuantity.TabIndex = 1;
            // 
            // lblPrice
            // 
            lblPrice.Location = new Point(30, 100);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(100, 23);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "Price:";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(140, 100);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(250, 23);
            txtPrice.TabIndex = 2;
            // 
            // btnSubmitOrder
            // 
            btnSubmitOrder.Location = new Point(140, 140);
            btnSubmitOrder.Name = "btnSubmitOrder";
            btnSubmitOrder.Size = new Size(250, 30);
            btnSubmitOrder.TabIndex = 3;
            btnSubmitOrder.Text = "Submit Order";
            btnSubmitOrder.UseVisualStyleBackColor = true;
            btnSubmitOrder.Click += BtnSubmitOrder_Click;
            // 
            // btnViewOrders
            // 
            btnViewOrders.Location = new Point(140, 180);
            btnViewOrders.Name = "btnViewOrders";
            btnViewOrders.Size = new Size(250, 30);
            btnViewOrders.TabIndex = 4;
            btnViewOrders.Text = "View Orders";
            btnViewOrders.UseVisualStyleBackColor = true;
            btnViewOrders.Click += BtnViewOrders_Click;
            // 
            // lblStatus
            // 
            lblStatus.ForeColor = Color.Red;
            lblStatus.Location = new Point(30, 220);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(500, 40);
            lblStatus.TabIndex = 5;
            lblStatus.Click += lblStatus_Click;
            // 
            // dgvOrders
            // 
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.Location = new Point(30, 263);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.Size = new Size(711, 207);
            dgvOrders.TabIndex = 6;
            dgvOrders.CellContentClick += DgvOrders_CellContentClick;
            // 
            // dgvSignalR
            // 
            dgvSignalR.AllowUserToDeleteRows = false;
            dgvSignalR.Location = new Point(418, 20);
            dgvSignalR.Name = "dgvSignalR";
            dgvSignalR.Size = new Size(323, 190);
            dgvSignalR.TabIndex = 7;
            dgvSignalR.CellContentClick += dvgSignalR_CellContentClick;
            // 
            // OrderForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(790, 500);
            Controls.Add(comboBoxProducts);
            Controls.Add(lblProductName);
            Controls.Add(txtProductName);
            Controls.Add(lblQuantity);
            Controls.Add(txtQuantity);
            Controls.Add(lblPrice);
            Controls.Add(txtPrice);
            Controls.Add(btnSubmitOrder);
            Controls.Add(btnViewOrders);
            Controls.Add(lblStatus);
            Controls.Add(dgvOrders);
            Controls.Add(dgvSignalR);
            Name = "OrderForm";
            Text = "Submit Order";
            Load += OrderForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSignalR).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        // added that function to handle async loading in designer only
        //private async void OrderForm_Load(object sender, EventArgs e)
        //{
        //    await OrderForm_LoadAsync(sender, e);
        //}
        private void DgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            throw new NotImplementedException();
        }
        private ComboBox comboBoxProducts;
    }
}
