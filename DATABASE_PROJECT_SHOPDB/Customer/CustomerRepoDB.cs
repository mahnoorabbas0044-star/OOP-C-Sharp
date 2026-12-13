using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DATABASE_PROJECT_SHOPDB.Customer
{
    internal class CustomerRepoDB
    {
        private readonly string DbConnection =
                @"Data Source=DESKTOP-BOAT55Q\SQLEXPRESS;Initial Catalog=ShopDB;Integrated Security=True;TrustServerCertificate=True";

            public bool Create(CustomerModel customer)
            {
                using (SqlConnection sql = new SqlConnection(DbConnection))
                {
                    string query = "INSERT INTO customers (Name, Phone, Address) VALUES (@Name, @Phone, @Address)";
                    SqlCommand cmd = new SqlCommand(query, sql);
                    cmd.Parameters.AddWithValue("@Name", customer.Name);
                    cmd.Parameters.AddWithValue("@Phone", customer.Phone);
                    cmd.Parameters.AddWithValue("@Address", customer.Address);
                    sql.Open();
                    int row_affected = cmd.ExecuteNonQuery();
                    if (row_affected > 0)
                    {
                        return true;
                    }
                }
                return false;
            }

            public bool Update(CustomerModel customer)
            {
                using (SqlConnection sql = new SqlConnection(DbConnection))
                {
                    string query = "UPDATE customers SET Name=@Name, Phone=@Phone, Address=@Address WHERE Id=@Id";
                    SqlCommand cmd = new SqlCommand(query, sql);
                    cmd.Parameters.AddWithValue("@Id", customer.Id);
                    cmd.Parameters.AddWithValue("@Name", customer.Name);
                    cmd.Parameters.AddWithValue("@Phone", customer.Phone);
                    cmd.Parameters.AddWithValue("@Address", customer.Address);
                    sql.Open();
                    int row_affected = cmd.ExecuteNonQuery();
                    if (row_affected > 0)
                    {
                        return true;
                    }
                }
                return false;
            }

            public bool Delete(int id)
            {
                using (SqlConnection sql = new SqlConnection(DbConnection))
                {
                    string query = "DELETE FROM customers WHERE Id=@Id";
                    SqlCommand cmd = new SqlCommand(query, sql);
                    cmd.Parameters.AddWithValue("@Id", id);
                    sql.Open();
                    int row_affected = cmd.ExecuteNonQuery();
                    if (row_affected > 0)
                    {
                        return true;
                    }
                }
                return false;
            }
            public CustomerModel Find(int id)
            {
                using (SqlConnection sql = new SqlConnection(DbConnection))
                {
                    string query = "SELECT * FROM customers WHERE Id=@Id";
                    SqlCommand cmd = new SqlCommand(query, sql);
                    cmd.Parameters.AddWithValue("@Id", id);
                    sql.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        CustomerModel customer = new CustomerModel
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Phone = reader["Phone"].ToString(),
                            Address = reader["Address"].ToString()
                        };
                        return customer;
                    }
                }
                return null;
            }
            public List<CustomerModel> FindByName(string name)
            {
                List<CustomerModel> customers = new List<CustomerModel>();
                using (SqlConnection sql = new SqlConnection(DbConnection))
                {
                    string query = "SELECT * FROM customers WHERE Name LIKE @Name";
                    SqlCommand cmd = new SqlCommand(query, sql);
                    cmd.Parameters.AddWithValue("@Name", "%" + name + "%");
                    sql.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        CustomerModel customer = new CustomerModel
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Phone = reader["Phone"].ToString(),
                            Address = reader["Address"].ToString()
                        };
                        customers.Add(customer);
                    }
                }
                return customers;
            }

            public bool PhoneExists(string phone)
            {
                using (SqlConnection sql = new SqlConnection(DbConnection))
                {
                    string query = "SELECT COUNT(*) FROM customers WHERE Phone=@Phone";
                    SqlCommand cmd = new SqlCommand(query, sql);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    sql.Open();
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        return true;
                    }
                }
                return false;
            }

            public List<CustomerModel> GetAll()
            {
                List<CustomerModel> customers = new List<CustomerModel>();
                using (SqlConnection sql = new SqlConnection(DbConnection))
                {
                    string query = "SELECT * FROM customers";
                    SqlCommand cmd = new SqlCommand(query, sql);
                    sql.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        CustomerModel customer = new CustomerModel
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Phone = reader["Phone"].ToString(),
                            Address = reader["Address"].ToString()
                        };
                        customers.Add(customer);
                    }
                }
                return customers;
            }
        
    }
}

