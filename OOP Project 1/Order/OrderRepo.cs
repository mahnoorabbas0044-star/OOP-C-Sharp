using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP_Project_1.Customer;
using OOP_Project_1.Product;

namespace OOP_Project_1.Order
{
    internal class OrderRepo
    {
        private readonly string file = "order.txt";
        private CustomerService customerService = new CustomerService();
        private ProductService productService = new ProductService();
        public OrderRepo() { }
        public void SaveInFile(OrderModel order)
        {
            using (StreamWriter stream = new StreamWriter(file, true))
            {
                stream.WriteLine(order.ToString());
            }
        }
        public List<OrderModel> GetOrdersFromFile()
        {
            List<OrderModel> ordersList = new List<OrderModel>();
            if (!File.Exists(file))
            {
                return ordersList;
            }
            using(StreamReader stream = new StreamReader(file))
            {
                string line = "";
                while ((line = stream.ReadLine()) != null)
                {
                    string[] parts = line.Split(',');
                    int id = int.Parse(parts[0]);
                    int customerId = int.Parse(parts[1]);
                    string date = parts[2];

                    CustomerModel customer = customerService.SearchById(customerId);
                    if (customer == null)
                    {
                        continue;
                    }
                    OrderModel order = new OrderModel(id, customer, date);
                    for(int i=3; i+2 <parts.Length; i = i + 3)
                    {
                        string productName = parts[i];
                        int quantity = int.Parse(parts[i + 1]);
                        float price = float.Parse(parts[i + 2]);
                        ProductModel product = productService.SearchByName(productName);
                        OrderItemModel item = new OrderItemModel(product, quantity, price);
                        order.AddItem(item);
                        ordersList.Add(order);
                    }
                }
            }
            return ordersList;

        }
        public int GetHighestId()
        {
            int highest = 0;
            if (!File.Exists(file))
            {
                return highest;
            }
            foreach(string line in File.ReadAllLines(file))
            {
                string[] parts = line.Split(',');
                int id = int.Parse(parts[0]);
                if (id > highest)
                {
                    highest = id;
                }
            }
            return highest;
        }
        public bool DeleteOrderFromFile(int id)
        {
            if (!File.Exists(file))
            {
                return false;
            }
            List<string> remaining = new List<string>();
            bool deleted = false;
            foreach(string line in File.ReadAllLines(file))
            {
                string[] parts = line.Split(',');
                if(!deleted && parts[0] == id.ToString())
                {
                    deleted = true;
                }
                else if(line != "")
                {
                    remaining.Add(line);
                }
            }
            if (deleted)
            {
                File.WriteAllLines(file, remaining);
            }
            return deleted;
        }
    }
}
