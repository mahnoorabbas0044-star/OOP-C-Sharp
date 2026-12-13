namespace FirstDesktopApp.Forms
{
    partial class ProductForm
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
            txtName = new TextBox();
            txtDescription = new TextBox();
            txtPurchasePrice = new TextBox();
            txtSalePrice = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtDiscount = new TextBox();
            txtStock = new TextBox();
            txtCategory = new TextBox();
            btnAdd = new Button();
            btnUpdatePrice = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnViewAll = new Button();
            btnClear = new Button();
            btnCheapest = new Button();
            btnMostExpensive = new Button();
            btnSortPrice = new Button();
            btnSortName = new Button();
            btnBack = new Button();
            dgvProducts = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.Location = new Point(280, 10);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(368, 46);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "Product Management";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 73);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 1;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 108);
            label2.Name = "label2";
            label2.Size = new Size(85, 20);
            label2.TabIndex = 2;
            label2.Text = "Description";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 143);
            label3.Name = "label3";
            label3.Size = new Size(103, 20);
            label3.TabIndex = 3;
            label3.Text = "Purchase Price";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 178);
            label4.Name = "label4";
            label4.Size = new Size(73, 20);
            label4.TabIndex = 4;
            label4.Text = "Sale Price";
            // 
            // txtName
            // 
            txtName.Location = new Point(150, 70);
            txtName.Name = "txtName";
            txtName.Size = new Size(180, 27);
            txtName.TabIndex = 5;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(150, 105);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(180, 27);
            txtDescription.TabIndex = 6;
            // 
            // txtPurchasePrice
            // 
            txtPurchasePrice.Location = new Point(150, 140);
            txtPurchasePrice.Name = "txtPurchasePrice";
            txtPurchasePrice.Size = new Size(180, 27);
            txtPurchasePrice.TabIndex = 7;
            // 
            // txtSalePrice
            // 
            txtSalePrice.Location = new Point(150, 175);
            txtSalePrice.Name = "txtSalePrice";
            txtSalePrice.Size = new Size(180, 27);
            txtSalePrice.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(350, 73);
            label5.Name = "label5";
            label5.Size = new Size(67, 20);
            label5.TabIndex = 9;
            label5.Text = "Discount";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(350, 108);
            label6.Name = "label6";
            label6.Size = new Size(45, 20);
            label6.TabIndex = 10;
            label6.Text = "Stock";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(350, 143);
            label7.Name = "label7";
            label7.Size = new Size(69, 20);
            label7.TabIndex = 11;
            label7.Text = "Category";
            // 
            // txtDiscount
            // 
            txtDiscount.Location = new Point(440, 70);
            txtDiscount.Name = "txtDiscount";
            txtDiscount.Size = new Size(120, 27);
            txtDiscount.TabIndex = 12;
            // 
            // txtStock
            // 
            txtStock.Location = new Point(440, 105);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(120, 27);
            txtStock.TabIndex = 13;
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(440, 140);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(120, 27);
            txtCategory.TabIndex = 14;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(600, 60);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 32);
            btnAdd.TabIndex = 15;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdatePrice
            // 
            btnUpdatePrice.Location = new Point(600, 98);
            btnUpdatePrice.Name = "btnUpdatePrice";
            btnUpdatePrice.Size = new Size(120, 32);
            btnUpdatePrice.TabIndex = 16;
            btnUpdatePrice.Text = "Update Price";
            btnUpdatePrice.UseVisualStyleBackColor = true;
            btnUpdatePrice.Click += btnUpdatePrice_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(600, 136);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 32);
            btnDelete.TabIndex = 17;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(600, 174);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(120, 32);
            btnSearch.TabIndex = 18;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnViewAll
            // 
            btnViewAll.Location = new Point(600, 212);
            btnViewAll.Name = "btnViewAll";
            btnViewAll.Size = new Size(120, 32);
            btnViewAll.TabIndex = 19;
            btnViewAll.Text = "View All";
            btnViewAll.UseVisualStyleBackColor = true;
            btnViewAll.Click += btnViewAll_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(600, 250);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(120, 32);
            btnClear.TabIndex = 20;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnCheapest
            // 
            btnCheapest.Location = new Point(740, 60);
            btnCheapest.Name = "btnCheapest";
            btnCheapest.Size = new Size(120, 32);
            btnCheapest.TabIndex = 21;
            btnCheapest.Text = "Cheapest";
            btnCheapest.UseVisualStyleBackColor = true;
            btnCheapest.Click += btnCheapest_Click;
            // 
            // btnMostExpensive
            // 
            btnMostExpensive.Location = new Point(740, 98);
            btnMostExpensive.Name = "btnMostExpensive";
            btnMostExpensive.Size = new Size(120, 32);
            btnMostExpensive.TabIndex = 22;
            btnMostExpensive.Text = "Most Expensive";
            btnMostExpensive.UseVisualStyleBackColor = true;
            btnMostExpensive.Click += btnMostExpensive_Click;
            // 
            // btnSortPrice
            // 
            btnSortPrice.Location = new Point(740, 136);
            btnSortPrice.Name = "btnSortPrice";
            btnSortPrice.Size = new Size(120, 32);
            btnSortPrice.TabIndex = 23;
            btnSortPrice.Text = "Sort by Price";
            btnSortPrice.UseVisualStyleBackColor = true;
            btnSortPrice.Click += btnSortPrice_Click;
            // 
            // btnSortName
            // 
            btnSortName.Location = new Point(740, 174);
            btnSortName.Name = "btnSortName";
            btnSortName.Size = new Size(120, 32);
            btnSortName.TabIndex = 24;
            btnSortName.Text = "Sort by Name";
            btnSortName.UseVisualStyleBackColor = true;
            btnSortName.Click += btnSortName_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(740, 212);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(120, 32);
            btnBack.TabIndex = 25;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(20, 300);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersWidth = 51;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(900, 650);
            dgvProducts.TabIndex = 26;
            dgvProducts.CellClick += dgvProducts_CellClick;
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 603);
            Controls.Add(dgvProducts);
            Controls.Add(btnBack);
            Controls.Add(btnSortName);
            Controls.Add(btnSortPrice);
            Controls.Add(btnMostExpensive);
            Controls.Add(btnCheapest);
            Controls.Add(btnClear);
            Controls.Add(btnViewAll);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdatePrice);
            Controls.Add(btnAdd);
            Controls.Add(txtCategory);
            Controls.Add(txtStock);
            Controls.Add(txtDiscount);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtSalePrice);
            Controls.Add(txtPurchasePrice);
            Controls.Add(txtDescription);
            Controls.Add(txtName);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblHeading);
            Name = "ProductForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Product Management";
            Load += ProductForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeading;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtName;
        private TextBox txtDescription;
        private TextBox txtPurchasePrice;
        private TextBox txtSalePrice;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtDiscount;
        private TextBox txtStock;
        private TextBox txtCategory;
        private Button btnAdd;
        private Button btnUpdatePrice;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnViewAll;
        private Button btnClear;
        private Button btnCheapest;
        private Button btnMostExpensive;
        private Button btnSortPrice;
        private Button btnSortName;
        private Button btnBack;
        private DataGridView dgvProducts;
    }
}