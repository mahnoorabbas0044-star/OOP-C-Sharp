namespace FirstDesktopApp.Forms
{
    partial class OrderForm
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
            lblHeading = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtCustomerId = new TextBox();
            txtDate = new TextBox();
            txtProductName = new TextBox();
            txtQuantity = new TextBox();
            txtOrderId = new TextBox();
            label5 = new Label();
            label6 = new Label();
            lblTotal = new Label();
            btnAddItem = new Button();
            btnPlaceOrder = new Button();
            btnCancelOrder = new Button();
            btnSearchOrder = new Button();
            btnCustomerOrders = new Button();
            btnViewAll = new Button();
            btnClear = new Button();
            btnBack = new Button();
            label7 = new Label();
            label8 = new Label();
            dgvItems = new DataGridView();
            dgvOrders = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.Location = new Point(330, 10);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(334, 46);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "Order Management";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 73);
            label1.Name = "label1";
            label1.Size = new Size(87, 20);
            label1.TabIndex = 1;
            label1.Text = "CustomerID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 108);
            label2.Name = "label2";
            label2.Size = new Size(135, 20);
            label2.TabIndex = 2;
            label2.Text = "Date(dd-mm-yyyy)";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 143);
            label3.Name = "label3";
            label3.Size = new Size(104, 20);
            label3.TabIndex = 3;
            label3.Text = "Product Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 178);
            label4.Name = "label4";
            label4.Size = new Size(65, 20);
            label4.TabIndex = 4;
            label4.Text = "Quantity";
            // 
            // txtCustomerId
            // 
            txtCustomerId.Location = new Point(160, 70);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.Size = new Size(180, 27);
            txtCustomerId.TabIndex = 5;
            // 
            // txtDate
            // 
            txtDate.Location = new Point(160, 105);
            txtDate.Name = "txtDate";
            txtDate.Size = new Size(180, 27);
            txtDate.TabIndex = 6;
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(160, 140);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(180, 27);
            txtProductName.TabIndex = 7;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(160, 175);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(180, 27);
            txtQuantity.TabIndex = 8;
            // 
            // txtOrderId
            // 
            txtOrderId.Location = new Point(470, 70);
            txtOrderId.Name = "txtOrderId";
            txtOrderId.Size = new Size(120, 27);
            txtOrderId.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(380, 73);
            label5.Name = "label5";
            label5.Size = new Size(66, 20);
            label5.TabIndex = 10;
            label5.Text = "Order ID";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(380, 108);
            label6.Name = "label6";
            label6.Size = new Size(45, 20);
            label6.TabIndex = 11;
            label6.Text = "Total:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(470, 108);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(24, 28);
            lblTotal.TabIndex = 12;
            lblTotal.Text = "0";
            // 
            // btnAddItem
            // 
            btnAddItem.Location = new Point(640, 60);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(94, 29);
            btnAddItem.TabIndex = 13;
            btnAddItem.Text = "Add Item";
            btnAddItem.UseVisualStyleBackColor = true;
            btnAddItem.Click += btnAddItem_Click;
            // 
            // btnPlaceOrder
            // 
            btnPlaceOrder.Location = new Point(640, 98);
            btnPlaceOrder.Name = "btnPlaceOrder";
            btnPlaceOrder.Size = new Size(94, 29);
            btnPlaceOrder.TabIndex = 14;
            btnPlaceOrder.Text = "Place Order";
            btnPlaceOrder.UseVisualStyleBackColor = true;
            btnPlaceOrder.Click += btnPlaceOrder_Click;
            // 
            // btnCancelOrder
            // 
            btnCancelOrder.Location = new Point(640, 136);
            btnCancelOrder.Name = "btnCancelOrder";
            btnCancelOrder.Size = new Size(140, 29);
            btnCancelOrder.TabIndex = 15;
            btnCancelOrder.Text = "Cancel Order\r\n";
            btnCancelOrder.UseVisualStyleBackColor = true;
            btnCancelOrder.Click += btnCancelOrder_Click;
            // 
            // btnSearchOrder
            // 
            btnSearchOrder.Location = new Point(640, 174);
            btnSearchOrder.Name = "btnSearchOrder";
            btnSearchOrder.Size = new Size(140, 29);
            btnSearchOrder.TabIndex = 16;
            btnSearchOrder.Text = "Search Order";
            btnSearchOrder.UseVisualStyleBackColor = true;
            btnSearchOrder.Click += btnSearchOrder_Click;
            // 
            // btnCustomerOrders
            // 
            btnCustomerOrders.Location = new Point(785, 60);
            btnCustomerOrders.Name = "btnCustomerOrders";
            btnCustomerOrders.Size = new Size(140, 29);
            btnCustomerOrders.TabIndex = 17;
            btnCustomerOrders.Text = "Customer Orders";
            btnCustomerOrders.UseVisualStyleBackColor = true;
            btnCustomerOrders.Click += btnCustomerOrders_Click;
            // 
            // btnViewAll
            // 
            btnViewAll.Location = new Point(785, 98);
            btnViewAll.Name = "btnViewAll";
            btnViewAll.Size = new Size(94, 29);
            btnViewAll.TabIndex = 18;
            btnViewAll.Text = "View All";
            btnViewAll.UseVisualStyleBackColor = true;
            btnViewAll.Click += btnViewAll_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(785, 136);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 19;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(785, 174);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 20;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(20, 212);
            label7.Name = "label7";
            label7.Size = new Size(189, 23);
            label7.TabIndex = 21;
            label7.Text = "Items in current Order";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(20, 372);
            label8.Name = "label8";
            label8.Size = new Size(64, 23);
            label8.TabIndex = 22;
            label8.Text = "Orders";
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.Location = new Point(20, 235);
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersWidth = 51;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(890, 130);
            dgvItems.TabIndex = 23;
            // 
            // dgvOrders
            // 
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Location = new Point(20, 395);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersWidth = 51;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.Size = new Size(890, 200);
            dgvOrders.TabIndex = 24;
            dgvOrders.CellClick += dgvOrders_CellClick;
            // 
            // OrderForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(932, 603);
            Controls.Add(dgvOrders);
            Controls.Add(dgvItems);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnViewAll);
            Controls.Add(btnCustomerOrders);
            Controls.Add(btnSearchOrder);
            Controls.Add(btnCancelOrder);
            Controls.Add(btnPlaceOrder);
            Controls.Add(btnAddItem);
            Controls.Add(lblTotal);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtOrderId);
            Controls.Add(txtQuantity);
            Controls.Add(txtProductName);
            Controls.Add(txtDate);
            Controls.Add(txtCustomerId);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblHeading);
            Name = "OrderForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Order Managment";
            Load += OrderForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeading;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtCustomerId;
        private TextBox txtDate;
        private TextBox txtProductName;
        private TextBox txtQuantity;
        private TextBox txtOrderId;
        private Label label5;
        private Label label6;
        private Label lblTotal;
        private Button btnAddItem;
        private Button btnPlaceOrder;
        private Button btnCancelOrder;
        private Button btnSearchOrder;
        private Button btnCustomerOrders;
        private Button btnViewAll;
        private Button btnClear;
        private Button btnBack;
        private Label label7;
        private Label label8;
        private DataGridView dgvItems;
        private DataGridView dgvOrders;
    }
}