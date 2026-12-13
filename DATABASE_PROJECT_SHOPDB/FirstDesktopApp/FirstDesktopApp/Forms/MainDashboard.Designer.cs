namespace FirstDesktopApp
{
    partial class MainDashboard
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblHeading = new Label();
            btnCustomer = new Button();
            btnProduct = new Button();
            btnOrder = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.Location = new Point(97, 56);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(381, 54);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "Shop Management";
            // 
            // btnCustomer
            // 
            btnCustomer.Location = new Point(187, 127);
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Size = new Size(200, 45);
            btnCustomer.TabIndex = 1;
            btnCustomer.Text = "Customer";
            btnCustomer.UseVisualStyleBackColor = true;
            btnCustomer.Click += btnCustomer_Click;
            // 
            // btnProduct
            // 
            btnProduct.Location = new Point(187, 201);
            btnProduct.Name = "btnProduct";
            btnProduct.Size = new Size(200, 45);
            btnProduct.TabIndex = 2;
            btnProduct.Text = "Product";
            btnProduct.UseVisualStyleBackColor = true;
            btnProduct.Click += btnProduct_Click;
            // 
            // btnOrder
            // 
            btnOrder.Location = new Point(187, 275);
            btnOrder.Name = "btnOrder";
            btnOrder.Size = new Size(200, 45);
            btnOrder.TabIndex = 3;
            btnOrder.Text = "Order";
            btnOrder.UseVisualStyleBackColor = true;
            btnOrder.Click += btnOrder_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(187, 349);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(200, 45);
            btnExit.TabIndex = 4;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // MainDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 453);
            Controls.Add(btnExit);
            Controls.Add(btnOrder);
            Controls.Add(btnProduct);
            Controls.Add(btnCustomer);
            Controls.Add(lblHeading);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Shop Management";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeading;
        private Button btnCustomer;
        private Button btnProduct;
        private Button btnOrder;
        private Button btnExit;
    }
}
