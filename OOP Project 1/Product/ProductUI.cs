using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Project_1.Product
{
    internal class ProductUI
    {
        ProductService service = new ProductService();
        public void ProductDriver()
        {
            while (true)
            {
                string option = ProductMenu();

                if (option == "1")
                {
                    ProductModel product = TakeInput();
                    service.SaveProduct(product);
                }
                else if (option == "2")
                {
                    UpdateProduct();
                }
                else if (option == "3")
                {
                    SearchProduct();
                }
                else if (option == "4")
                {
                    DisplayAll();
                }
                else if (option == "5")
                {
                    DeleteProduct();
                }
                else if (option == "6")
                {
                    ViewCheapest();
                }
                else if (option == "7")
                {
                    ViewMostExpensive();
                }
                else if (option == "8")
                {
                    LowStock();
                }
                else if (option == "9")
                {
                    ShowInventoryValue();
                }
                else if (option == "10")
                {
                    SortbyPrice();
                }
                else if (option == "11")
                {
                    SortbyName();
                }
                else if (option == "12")
                {
                    RestockProduct();
                }
                else if (option == "13")
                {
                    GetFilteredData();
                }
                else if (option == "14")
                {
                    break;
                }
                else { Console.WriteLine("Wrong option selected"); }
            }
        }

        public void UpdateProduct()
        {
            Console.WriteLine("Enter product name");
            string name = Console.ReadLine();
            Console.WriteLine("Enter product price");
            float price = float.Parse(Console.ReadLine());

            service.UpdateProductPrice(name, price);
        }

        public void DeleteProduct()
        {
            Console.WriteLine("Enter product name");
            string name = Console.ReadLine();

            service.DeleteProduct(name);
        }

        public void DisplayAll()
        {
            List<ProductModel> products = service.GetAllData();
            foreach(ProductModel p in products)
            {
                Console.WriteLine(p.ToString());
            }
            Console.ReadKey();
        }
        public void GetFilteredData()
        {
            List<ProductModel> products = service.GetFilteredData();
            foreach (ProductModel product in products)
            {
                Console.WriteLine(product.ToString());
            }
        }
        public void SearchProduct()
        {
            Console.WriteLine("Enter the product name you want to search: ");
            string name = Console.ReadLine();
            ProductModel product = service.SearchByName(name);
            if (product == null)
            {
                Console.WriteLine("Product cannot be found");
            }
            else
            {
                Console.WriteLine(product.ToString());
            }
            Console.ReadKey();
        }
        public void AddProduct()
        {
            ProductModel product = TakeInput();
            service.SaveProduct(product);
            Console.WriteLine("Product has been added");
            Console.ReadKey();
        }

        public void ViewCheapest()
        {
            ProductModel product = service.GetCheapest();
            Console.WriteLine("Cheapest product is: " + product.ToString());
            Console.ReadKey();
        }

        public void ViewMostExpensive()
        {
            ProductModel product = service.GetMostExpensive();
            Console.WriteLine("Most expensive product is:" + product.ToString());
            Console.ReadKey();
        }

        public void LowStock()
        {
            List<ProductModel> products = service.GetLowStockProducts();
            Console.WriteLine("Products with low stock are:");
            if(products.Count == 0)
            {
                Console.WriteLine("No low stocked products");
            }
            foreach(ProductModel product in products)
            {
                Console.WriteLine(product.ToString());
            }
            Console.ReadKey();
        }
        public void ShowInventoryValue()
        {
            float cost = service.CalculateInventoryCost();
            Console.WriteLine("Total Inventory value(purchase price): " + cost);
            float sale = service.CalculateInventorySaleValue();
            Console.WriteLine("Total Inventory value(sale price): " + sale);
            Console.ReadKey();
        }
        public void SortbyPrice()
        {
            List<ProductModel> products = service.SortbyPrice();
            foreach(ProductModel product in products)
            {
                Console.WriteLine("Sorted by price: " + product.ToString());
            }
            Console.ReadKey();
        }

        public void SortbyName()
        {
            List<ProductModel> products = service.SortByName();
            foreach (ProductModel product in products)
            {
                Console.WriteLine("Sorted by name: " + product.ToString());
            }
            Console.ReadKey();
        }

        public void RestockProduct()
        {
            Console.WriteLine("Enter product name");
            string name = Console.ReadLine();
            Console.WriteLine("Enter quantity to restock");
            int quantity = int.Parse(Console.ReadLine());
            ProductModel product = service.SearchByName(name);
            service.RestockProduct(name, quantity);
            Console.WriteLine("Product is restocked");
            Console.ReadKey();
        } 

        public ProductModel TakeInput()
        {
            Console.WriteLine("Enter product name");
            string name = Console.ReadLine();
            Console.WriteLine("Enter product description");
            string description = Console.ReadLine();
            Console.WriteLine("Enter purchase price");
            float pprice = float.Parse(Console.ReadLine());
            Console.WriteLine("Enter sale price");
            float sprice = float.Parse(Console.ReadLine());
            Console.WriteLine("Enter discount");
            float discount = float.Parse(Console.ReadLine());
            Console.WriteLine("Enter stock");
            int stock = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter product category");
            string category = Console.ReadLine();

            ProductModel product = new ProductModel(name, description, pprice, sprice, discount,stock,category);
            return product;
        }
        public void DisplayTable()
        {
            Console.WriteLine("-----------------------------------------------------------");
            Console.WriteLine("No. of matching records" + matchingRecord);
            Console.WriteLine("total numeric field" + total);
            Console.WriteLine("Lowest value" + LowestMatched);
            Console.WriteLine("Highest value" + HighestMatched);

        }
        public string ProductMenu()
        {
            Console.WriteLine("=============================");
            Console.WriteLine("  Product Management System  ");
            Console.WriteLine("=============================");
            Console.WriteLine("1 Add Product");
            Console.WriteLine("2 Update Products");
            Console.WriteLine("3 Search Product");
            Console.WriteLine("4 View All products");
            Console.WriteLine("5 Delete Product");
            Console.WriteLine("6 View Cheapest Product");
            Console.WriteLine("7 View Most Expensive Product");
            Console.WriteLine("8 View Low Stock Products");
            Console.WriteLine("9 Calculate Total Inventory Value");
            Console.WriteLine("10 Sort Products by Price");
            Console.WriteLine("11 Sort Products by Name");
            Console.WriteLine("12 Restock Products");
            Console.WriteLine("13 View Filtered Data");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("14 Back");
            Console.ForegroundColor = ConsoleColor.White;
            string option = Console.ReadLine();
            return option;
        }
    }
}
