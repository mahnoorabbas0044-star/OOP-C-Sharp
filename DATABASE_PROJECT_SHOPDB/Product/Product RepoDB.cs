using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DATABASE_PROJECT_SHOPDB.Product
{
    internal class Product_RepoDB
    {
        private readonly string DbConnection =
                @"Data Source=DESKTOP-BOAT55Q\SQLEXPRESS;Initial Catalog=ShopDB;Integrated Security=True;TrustServerCertificate=True";

            public bool Create(ProductModel product)
            {
                using (SqlConnection sql = new SqlConnection(DbConnection))
                {
                    string query = @"INSERT INTO oop_products (Name, Description, PurchasePrice, SalePrice, Discount, Stock, Category)
                                 VALUES (@Name, @Description, @PurchasePrice, @SalePrice, @Discount, @Stock, @Category)";
                    SqlCommand cmd = new SqlCommand(query, sql);
                    cmd.Parameters.AddWithValue("@Name", product.Name);
                    cmd.Parameters.AddWithValue("@Description", product.Description);
                    cmd.Parameters.AddWithValue("@PurchasePrice", product.PurchasePrice);
                    cmd.Parameters.AddWithValue("@SalePrice", product.SalePrice);
                    cmd.Parameters.AddWithValue("@Discount", product.Discount);
                    cmd.Parameters.AddWithValue("@Stock", product.Stock);
                    cmd.Parameters.AddWithValue("@Category", product.Category);
                    sql.Open();
                    int row_affected = cmd.ExecuteNonQuery();
                    if (row_affected > 0)
                    {
                        return true;
                    }
                }
                return false;
            }

            public bool Update(ProductModel product)
            {
                using (SqlConnection sql = new SqlConnection(DbConnection))
                {
                    string query = @"UPDATE oop_products SET Description=@Description, PurchasePrice=@PurchasePrice,
                                 SalePrice=@SalePrice, Discount=@Discount, Stock=@Stock, Category=@Category
                                 WHERE Name=@Name";
                    SqlCommand cmd = new SqlCommand(query, sql);
                    cmd.Parameters.AddWithValue("@Name", product.Name);
                    cmd.Parameters.AddWithValue("@Description", product.Description);
                    cmd.Parameters.AddWithValue("@PurchasePrice", product.PurchasePrice);
                    cmd.Parameters.AddWithValue("@SalePrice", product.SalePrice);
                    cmd.Parameters.AddWithValue("@Discount", product.Discount);
                    cmd.Parameters.AddWithValue("@Stock", product.Stock);
                    cmd.Parameters.AddWithValue("@Category", product.Category);
                    sql.Open();
                    int row_affected = cmd.ExecuteNonQuery();
                    if (row_affected > 0)
                    {
                        return true;
                    }
                }
                return false;
            }

            public bool Delete(string name)
            {
                using (SqlConnection sql = new SqlConnection(DbConnection))
                {
                    string query = "DELETE FROM oop_products WHERE Name=@Name";
                    SqlCommand cmd = new SqlCommand(query, sql);
                    cmd.Parameters.AddWithValue("@Name", name);
                    sql.Open();
                    int row_affected = cmd.ExecuteNonQuery();
                    if (row_affected > 0)
                    {
                        return true;
                    }
                }
                return false;
            }

            // Returns null if no product has this name
            public ProductModel Find(string name)
            {
                using (SqlConnection sql = new SqlConnection(DbConnection))
                {
                    string query = "SELECT * FROM oop_products WHERE Name=@Name";
                    SqlCommand cmd = new SqlCommand(query, sql);
                    cmd.Parameters.AddWithValue("@Name", name);
                    sql.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        ProductModel product = new ProductModel
                        {
                            Name = reader["Name"].ToString(),
                            Description = reader["Description"].ToString(),
                            PurchasePrice = Convert.ToSingle(reader["PurchasePrice"]),
                            SalePrice = Convert.ToSingle(reader["SalePrice"]),
                            Discount = Convert.ToSingle(reader["Discount"]),
                            Stock = Convert.ToInt32(reader["Stock"]),
                            Category = reader["Category"].ToString()
                        };
                        return product;
                    }
                }
                return null;
            }

            public List<ProductModel> GetAll()
            {
                List<ProductModel> products = new List<ProductModel>();
                using (SqlConnection sql = new SqlConnection(DbConnection))
                {
                    string query = "SELECT * FROM oop_products";
                    SqlCommand cmd = new SqlCommand(query, sql);
                    sql.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        ProductModel product = new ProductModel
                        {
                            Name = reader["Name"].ToString(),
                            Description = reader["Description"].ToString(),
                            PurchasePrice = Convert.ToSingle(reader["PurchasePrice"]),
                            SalePrice = Convert.ToSingle(reader["SalePrice"]),
                            Discount = Convert.ToSingle(reader["Discount"]),
                            Stock = Convert.ToInt32(reader["Stock"]),
                            Category = reader["Category"].ToString()
                        };
                        products.Add(product);
                    }
                }
                return products;
            }
        
    }
}

