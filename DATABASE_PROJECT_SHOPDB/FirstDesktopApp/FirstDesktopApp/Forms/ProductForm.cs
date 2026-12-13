using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using FirstDesktopApp.Product;

namespace FirstDesktopApp.Forms
{
    public partial class ProductForm : Form
    {
        ProductService service = new ProductService();

        public ProductForm()
        {
            InitializeComponent();
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            ViewAll();
        }

        private void ShowProducts(List<ProductModel> products)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Name");
            table.Columns.Add("Description");
            table.Columns.Add("PurchasePrice");
            table.Columns.Add("SalePrice");
            table.Columns.Add("Discount");
            table.Columns.Add("FinalPrice");
            table.Columns.Add("Stock");
            table.Columns.Add("Category");

            foreach (ProductModel p in products)
            {
                table.Rows.Add(p.Name, p.Description, p.PurchasePrice, p.SalePrice, p.Discount, p.GetFinalPrice(), p.Stock, p.Category);
            }
            dgvProducts.DataSource = table;
        }

        private void ViewAll()
        {
            try
            {
                ShowProducts(service.GetAllData());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            txtName.Text = "";
            txtDescription.Text = "";
            txtPurchasePrice.Text = "";
            txtSalePrice.Text = "";
            txtDiscount.Text = "";
            txtStock.Text = "";
            txtCategory.Text = "";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            float purchasePrice, salePrice, discount;
            int stock;

            if (txtName.Text.Trim() == "" || txtDescription.Text.Trim() == "" || txtCategory.Text.Trim() == "")
            {
                MessageBox.Show("Please fill name, description and category");
                return;
            }
            if (!float.TryParse(txtPurchasePrice.Text, out purchasePrice) ||
                !float.TryParse(txtSalePrice.Text, out salePrice) ||
                !float.TryParse(txtDiscount.Text, out discount) ||
                !int.TryParse(txtStock.Text, out stock))
            {
                MessageBox.Show("Prices, discount and stock must be numbers");
                return;
            }

            try
            {
                ProductModel product = new ProductModel(txtName.Text.Trim(), txtDescription.Text.Trim(),
                    purchasePrice, salePrice, discount, stock, txtCategory.Text.Trim());

                if (service.SaveProduct(product))
                {
                    MessageBox.Show("Product added successfully");
                    ClearFields();
                    ViewAll();
                }
                else
                {
                    MessageBox.Show("A product with this name already exists");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        // Name aur Sale Price likh kar price update hoti hai
        private void btnUpdatePrice_Click(object sender, EventArgs e)
        {
            float salePrice;
            if (txtName.Text.Trim() == "" || !float.TryParse(txtSalePrice.Text, out salePrice))
            {
                MessageBox.Show("Enter the product name and a valid sale price");
                return;
            }

            try
            {
                if (service.UpdateProductPrice(txtName.Text.Trim(), salePrice))
                {
                    MessageBox.Show("Price updated successfully");
                    ClearFields();
                    ViewAll();
                }
                else
                {
                    MessageBox.Show("Product not found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Select a product from the table or enter its name");
                return;
            }

            DialogResult result = MessageBox.Show("Delete this product?", "Confirm", MessageBoxButtons.YesNo);
            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (service.DeleteProduct(txtName.Text.Trim()))
                {
                    MessageBox.Show("Product deleted successfully");
                    ClearFields();
                    ViewAll();
                }
                else
                {
                    MessageBox.Show("Product not found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete (product may be in orders): " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                ProductModel product = service.SearchByName(txtName.Text.Trim());
                if (product == null)
                {
                    MessageBox.Show("Product not found");
                    return;
                }
                ShowProducts(new List<ProductModel> { product });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            ViewAll();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnCheapest_Click(object sender, EventArgs e)
        {
            try
            {
                ProductModel product = service.GetCheapest();
                if (product == null)
                {
                    MessageBox.Show("No products found");
                    return;
                }
                ShowProducts(new List<ProductModel> { product });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnMostExpensive_Click(object sender, EventArgs e)
        {
            try
            {
                ProductModel product = service.GetMostExpensive();
                if (product == null)
                {
                    MessageBox.Show("No products found");
                    return;
                }
                ShowProducts(new List<ProductModel> { product });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnSortPrice_Click(object sender, EventArgs e)
        {
            try
            {
                ShowProducts(service.SortbyPrice());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnSortName_Click(object sender, EventArgs e)
        {
            try
            {
                ShowProducts(service.SortByName());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Table ki row par click karne se details textboxes mein aa jati hain
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
            txtName.Text = row.Cells["Name"].Value.ToString();
            txtDescription.Text = row.Cells["Description"].Value.ToString();
            txtPurchasePrice.Text = row.Cells["PurchasePrice"].Value.ToString();
            txtSalePrice.Text = row.Cells["SalePrice"].Value.ToString();
            txtDiscount.Text = row.Cells["Discount"].Value.ToString();
            txtStock.Text = row.Cells["Stock"].Value.ToString();
            txtCategory.Text = row.Cells["Category"].Value.ToString();
        }
    }
}