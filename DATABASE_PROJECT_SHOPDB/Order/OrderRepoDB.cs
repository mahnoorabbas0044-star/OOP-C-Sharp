using DATABASE_PROJECT_SHOPDB.Customer;
using DATABASE_PROJECT_SHOPDB.Product;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DATABASE_PROJECT_SHOPDB.Order
{
    internal class OrderRepoDB
    {
        private readonly string DbConnection =
                @"Data Source=DESKTOP-BOAT55Q\SQLEXPRESS;Initial Catalog=ShopDB;Integrated Security=True;TrustServerCertificate=True";

        private CustomerRepoDB customerRepo = new CustomerRepoDB();
        private Product_RepoDB productRepo = new Product_RepoDB();

        // Saves the order and all its items together (all or nothing)
        public bool Create(OrderModel order)
        {
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                sql.Open();
                SqlTransaction tx = sql.BeginTransaction();
                try
                {
                    string query = "INSERT INTO oop_orders (CustomerId, OrderDate) OUTPUT INSERTED.Id VALUES (@CustomerId, @OrderDate)";
                    SqlCommand cmd = new SqlCommand(query, sql, tx);
                    cmd.Parameters.AddWithValue("@CustomerId", order.Customer.Id);
                    cmd.Parameters.AddWithValue("@OrderDate", order.Date);
                    int orderId = (int)cmd.ExecuteScalar();

                    foreach (OrderItemModel item in order.Items)
                    {
                        string itemQuery = "INSERT INTO oop_order_items (OrderId, ProductName, Quantity, Price) VALUES (@OrderId, @ProductName, @Quantity, @Price)";
                        SqlCommand itemCmd = new SqlCommand(itemQuery, sql, tx);
                        itemCmd.Parameters.AddWithValue("@OrderId", orderId);
                        itemCmd.Parameters.AddWithValue("@ProductName", item.Product.Name);
                        itemCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                        itemCmd.Parameters.AddWithValue("@Price", item.Price);
                        itemCmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                    order.Id = orderId;
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }
        public bool Delete(int id)
        {
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM oop_orders WHERE Id=@Id";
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

        public OrderModel Find(int id)
        {
            List<OrderModel> orders = GetOrdersByQuery("SELECT * FROM oop_orders WHERE Id=@Value", id);
            if (orders.Count > 0)
            {
                return orders[0];
            }
            return null;
        }

        public List<OrderModel> FindByCustomer(int customerId)
        {
            return GetOrdersByQuery("SELECT * FROM oop_orders WHERE CustomerId=@Value", customerId);
        }

        public List<OrderModel> GetAll()
        {
            return GetOrdersByQuery("SELECT * FROM oop_orders", null);
        }

        public bool IsProductInOrders(string productName)
        {
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = "SELECT COUNT(*) FROM oop_order_items WHERE ProductName=@ProductName";
                SqlCommand cmd = new SqlCommand(query, sql);
                cmd.Parameters.AddWithValue("@ProductName", productName);
                sql.Open();
                int count = (int)cmd.ExecuteScalar();
                if (count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        private List<OrderModel> GetOrdersByQuery(string query, object value)
        {
            List<OrderModel> orders = new List<OrderModel>();
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                SqlCommand cmd = new SqlCommand(query, sql);
                if (value != null)
                {
                    cmd.Parameters.AddWithValue("@Value", value);
                }
                sql.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int customerId = Convert.ToInt32(reader["CustomerId"]);
                    CustomerModel customer = customerRepo.Find(customerId);
                    if (customer == null)
                    {
                        continue;
                    }
                    OrderModel order = new OrderModel(
                        Convert.ToInt32(reader["Id"]),
                        customer,
                        reader["OrderDate"].ToString());
                    orders.Add(order);
                }
            }

            foreach (OrderModel order in orders)
            {
                LoadItems(order);
            }
            return orders;
        }

        private void LoadItems(OrderModel order)
        {
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = "SELECT * FROM oop_order_items WHERE OrderId=@OrderId";
                SqlCommand cmd = new SqlCommand(query, sql);
                cmd.Parameters.AddWithValue("@OrderId", order.Id);
                sql.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string productName = reader["ProductName"].ToString();
                    int quantity = Convert.ToInt32(reader["Quantity"]);
                    float price = Convert.ToSingle(reader["Price"]);
                    ProductModel product = productRepo.Find(productName);
                    OrderItemModel item = new OrderItemModel(product, quantity, price);
                    order.AddItem(item);
                }
            }
        }


    }
}

