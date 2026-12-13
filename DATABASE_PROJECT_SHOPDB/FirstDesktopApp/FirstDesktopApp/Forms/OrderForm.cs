using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using FirstDesktopApp.Customer;
using FirstDesktopApp.Order;
using FirstDesktopApp.Product;

namespace FirstDesktopApp.Forms
{
    public partial class OrderForm : Form
    {
        OrderService orderService = new OrderService();
        CustomerService customerService = new CustomerService();
        ProductService productService = new ProductService();

        // Abhi banne wale order ke items (Place Order tak sirf yahan rehte hain)
        List<OrderItemModel> cart = new List<OrderItemModel>();

        public OrderForm()
        {
            InitializeComponent();
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            ShowCart();
            ViewAllOrders();
        }

        // Cart wali table aur total dikhata hai
        private void ShowCart()
        {
            DataTable table = new DataTable();
            table.Columns.Add("Product");
            table.Columns.Add("Quantity");
            table.Columns.Add("Price");
            table.Columns.Add("Total");

            float total = 0;
            foreach (OrderItemModel item in cart)
            {
                table.Rows.Add(item.Product.Name, item.Quantity, item.Price, item.GetTotal());
                total = total + item.GetTotal();
            }
            dgvItems.DataSource = table;
            lblTotal.Text = total.ToString();
        }

        // Orders wali table
        private void ShowOrders(List<OrderModel> orders)
        {
            DataTable table = new DataTable();
            table.Columns.Add("OrderId");
            table.Columns.Add("CustomerId");
            table.Columns.Add("CustomerName");
            table.Columns.Add("Date");
            table.Columns.Add("Items");
            table.Columns.Add("Total");

            foreach (OrderModel o in orders)
            {
                string items = "";
                foreach (OrderItemModel item in o.Items)
                {
                    if (items != "")
                    {
                        items = items + ", ";
                    }
                    string name = item.Product == null ? "?" : item.Product.Name;
                    items = items + name + " x " + item.Quantity;
                }
                table.Rows.Add(o.Id, o.Customer.Id, o.Customer.Name, o.Date, items, o.GetTotal());
            }
            dgvOrders.DataSource = table;
        }

        private void ViewAllOrders()
        {
            try
            {
                ShowOrders(orderService.GetAllOrders());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            txtCustomerId.Text = "";
            txtDate.Text = "";
            txtProductName.Text = "";
            txtQuantity.Text = "";
            txtOrderId.Text = "";
        }

        // Jin items ka stock kam ho chuka tha unhein wapas karta hai
        private void RestoreStock(List<OrderItemModel> items)
        {
            foreach (OrderItemModel item in items)
            {
                productService.RestockProduct(item.Product.Name, item.Quantity);
            }
        }

        private bool IsValidDate(string text)
        {
            DateTime date;
            return DateTime.TryParseExact(text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            int customerId;
            int quantity;

            if (!int.TryParse(txtCustomerId.Text, out customerId))
            {
                MessageBox.Show("Enter a valid customer id");
                return;
            }
            if (!IsValidDate(txtDate.Text))
            {
                MessageBox.Show("Enter the date as dd-mm-yyyy");
                return;
            }
            if (txtProductName.Text.Trim() == "" || !int.TryParse(txtQuantity.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Enter the product name and a quantity greater than 0");
                return;
            }

            try
            {
                CustomerModel customer = customerService.SearchById(customerId);
                if (customer == null)
                {
                    MessageBox.Show("Customer not found");
                    return;
                }

                ProductModel product = productService.SearchByName(txtProductName.Text.Trim());
                if (product == null)
                {
                    MessageBox.Show("Product not found");
                    return;
                }

                // Same product pehle se cart mein ho to uski quantity bhi gino
                int inCart = 0;
                foreach (OrderItemModel item in cart)
                {
                    if (item.Product.Name == product.Name)
                    {
                        inCart = inCart + item.Quantity;
                    }
                }

                int available = product.Stock - inCart;
                if (quantity > available)
                {
                    MessageBox.Show("Not enough stock (available: " + available + ")");
                    return;
                }

                cart.Add(new OrderItemModel(product, quantity, product.GetFinalPrice()));
                ShowCart();
                txtProductName.Text = "";
                txtQuantity.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            int customerId;

            if (cart.Count == 0)
            {
                MessageBox.Show("Add at least one item first");
                return;
            }
            if (!int.TryParse(txtCustomerId.Text, out customerId))
            {
                MessageBox.Show("Enter a valid customer id");
                return;
            }
            if (!IsValidDate(txtDate.Text))
            {
                MessageBox.Show("Enter the date as dd-mm-yyyy");
                return;
            }

            List<OrderItemModel> reduced = new List<OrderItemModel>();
            try
            {
                CustomerModel customer = customerService.SearchById(customerId);
                if (customer == null)
                {
                    MessageBox.Show("Customer not found");
                    return;
                }

                OrderModel order = new OrderModel(0, customer, txtDate.Text.Trim());
                foreach (OrderItemModel item in cart)
                {
                    order.AddItem(item);
                }

                // Pehle stock kam karo
                foreach (OrderItemModel item in cart)
                {
                    if (productService.ReduceStock(item.Product.Name, item.Quantity))
                    {
                        reduced.Add(item);
                    }
                    else
                    {
                        RestoreStock(reduced);
                        reduced.Clear();
                        MessageBox.Show("Not enough stock for " + item.Product.Name);
                        return;
                    }
                }

                // Phir order save karo
                bool saved = orderService.SaveOrder(order);
                if (!saved)
                {
                    RestoreStock(reduced);
                    reduced.Clear();
                    MessageBox.Show("Order could not be saved");
                    return;
                }

                reduced.Clear();
                MessageBox.Show("Order placed. Order ID: " + order.Id + ", Total: " + order.GetTotal());
                cart.Clear();
                ClearFields();
                ShowCart();
                ViewAllOrders();
            }
            catch (Exception ex)
            {
                RestoreStock(reduced);
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            int orderId;
            if (!int.TryParse(txtOrderId.Text, out orderId))
            {
                MessageBox.Show("Enter an order id or click an order in the table");
                return;
            }

            DialogResult result = MessageBox.Show("Cancel this order?", "Confirm", MessageBoxButtons.YesNo);
            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                OrderModel order = orderService.SearchById(orderId);
                if (order == null)
                {
                    MessageBox.Show("Order not found");
                    return;
                }

                if (orderService.DeleteOrder(orderId))
                {
                    foreach (OrderItemModel item in order.Items)
                    {
                        if (item.Product != null)
                        {
                            productService.RestockProduct(item.Product.Name, item.Quantity);
                        }
                    }
                    MessageBox.Show("Order is cancelled and stock is restored");
                    ClearFields();
                    ViewAllOrders();
                }
                else
                {
                    MessageBox.Show("Order not found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnSearchOrder_Click(object sender, EventArgs e)
        {
            int orderId;
            if (!int.TryParse(txtOrderId.Text, out orderId))
            {
                MessageBox.Show("Enter a valid order id");
                return;
            }

            try
            {
                OrderModel order = orderService.SearchById(orderId);
                if (order == null)
                {
                    MessageBox.Show("Order not found");
                    return;
                }
                ShowOrders(new List<OrderModel> { order });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnCustomerOrders_Click(object sender, EventArgs e)
        {
            int customerId;
            if (!int.TryParse(txtCustomerId.Text, out customerId))
            {
                MessageBox.Show("Enter a valid customer id");
                return;
            }

            try
            {
                List<OrderModel> orders = orderService.GetOrdersByCustomers(customerId);
                if (orders.Count == 0)
                {
                    MessageBox.Show("No orders found for this customer");
                }
                ShowOrders(orders);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            ViewAllOrders();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            cart.Clear();
            ShowCart();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Orders ki row par click karne se Order ID box mein aa jati hai
        private void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvOrders.Rows[e.RowIndex];
            txtOrderId.Text = row.Cells["OrderId"].Value.ToString();
        }
    }
}