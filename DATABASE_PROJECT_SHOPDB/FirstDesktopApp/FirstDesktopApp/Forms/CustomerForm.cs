using FirstDesktopApp.Customer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using System.Xml.Linq;

namespace FirstDesktopApp.Forms
{
    public partial class CustomerForm : Form
    {
        CustomerService service = new CustomerService();

        public CustomerForm()
        {
            InitializeComponent();
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            ViewAll();
        }

        private void ShowCustomers(List<CustomerModel> customers)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Id");
            table.Columns.Add("Name");
            table.Columns.Add("Phone");
            table.Columns.Add("Address");

            foreach (CustomerModel c in customers)
            {
                table.Rows.Add(c.Id, c.Name, c.Phone, c.Address);
            }
            dgvCustomers.DataSource = table;
        }

        private void ViewAll()
        {
            try
            {
                ShowCustomers(service.GetAllData());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            txtID.Text = "";
            txtName.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "" || txtPhone.Text.Trim() == "" || txtAddress.Text.Trim() == "")
            {
                MessageBox.Show("Please fill name, phone and address");
                return;
            }

            try
            {
                CustomerModel customer = new CustomerModel(0, txtName.Text.Trim(), txtPhone.Text.Trim(), txtAddress.Text.Trim());
                bool saved = service.SaveCustomer(customer);

                if (saved)
                {
                    MessageBox.Show("Customer added successfully");
                    ClearFields();
                    ViewAll();
                }
                else
                {
                    MessageBox.Show("A customer with this phone number already exists");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtID.Text, out id))
            {
                MessageBox.Show("Select a customer from the table first");
                return;
            }

            try
            {
                bool updated = service.UpdateCustomer(id, txtName.Text.Trim(), txtPhone.Text.Trim(), txtAddress.Text.Trim());

                if (updated)
                {
                    MessageBox.Show("Customer updated successfully");
                    ClearFields();
                    ViewAll();
                }
                else
                {
                    MessageBox.Show("Customer not found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update (phone may already exist): " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtID.Text, out id))
            {
                MessageBox.Show("Select a customer from the table first");
                return;
            }

            DialogResult result = MessageBox.Show("Delete this customer?", "Confirm", MessageBoxButtons.YesNo);
            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                bool deleted = service.DeleteCustomer(id);

                if (deleted)
                {
                    MessageBox.Show("Customer deleted successfully");
                    ClearFields();
                    ViewAll();
                }
                else
                {
                    MessageBox.Show("Customer not found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete (customer may have orders): " + ex.Message);
            }
        }

        // Name likh kar search karein
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                List<CustomerModel> found = service.SearchByName(txtName.Text.Trim());
                if (found.Count == 0)
                {
                    MessageBox.Show("Customer not found");
                }
                ShowCustomers(found);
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

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Table ki row par click karne se details textboxes mein aa jati hain
        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
            txtID.Text = row.Cells["Id"].Value.ToString();
            txtName.Text = row.Cells["Name"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            txtAddress.Text = row.Cells["Address"].Value.ToString();
        }
    }
}