using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP_Project_1.Customer;
using OOP_Project_1.Product;

namespace OOP_Project_1.Order
{
    internal class OrderUI
    {
        OrderService orderService = new OrderService();
        CustomerService customerService = new CustomerService();
        ProductService productService = new ProductService();
        public void OrderDriver()
        {
            while (true)
            {
                Console.Clear();
                string option = OrderMenu();
                if(option == "1")
                {
                    PlaceOrder();
                }
                else if (option == "2")
                {
                    SearchOrder();
                }
                else if (option == "3")
                {
                    ViewCustomerOrders();
                }
                else if (option == "4")
                {
                    DisplayAll();
                }
                else if (option == "5")
                {
                    CancelOrder();
                }
                else if (option == "6")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Wrong option is selected");
                    Console.ReadKey();

                }
            }
        }
        public void PlaceOrder()
        {
            Console.WriteLine("Enter customer id");
            int customerId = int.Parse(Console.ReadLine());
            CustomerModel customer = customerService.SearchById(customerId);
            Console.WriteLine("Enter Date : dd-mm-yyyy");
            string date = Console.ReadLine();
            OrderModel order = new OrderModel(0, customer, date);
            string more = "y";
            while(more == "y" || more == "Y")
            {
                Console.WriteLine("Enter product name: ");
                string productName = Console.ReadLine();
                ProductModel product = productService.SearchByName(productName);
                if(product == null)
                {
                    Console.WriteLine("Product not found");
                }
                else
                {
                    Console.WriteLine("Enter quantity(in stock: " + product.GetStock() + ")");
                    int quantity = int.Parse(Console.ReadLine());
                    if (quantity > product.GetStock())
                    {
                        Console.WriteLine("Not enough stock");
                    }
                    else
                    {
                        bool reduced = productService.ReduceStock(product.GetName(), quantity);
                        if (reduced)
                        {
                            OrderItemModel item = new OrderItemModel(product, quantity, product.GetSalePrice());
                            order.AddItem(item);
                            Console.WriteLine("Item added to the order");
                        }
                    }
                }
                Console.WriteLine("Add another product? (y/n)");
                more = Console.ReadLine();
            }
            orderService.SaveOrder(order);
            Console.WriteLine("Order is placed");
            PrintOrder(order);
            Console.ReadKey();
        }
        public void SearchOrder()
        {
            Console.WriteLine("Enter order id");
            int id = int.Parse(Console.ReadLine());
            OrderModel order = orderService.SearchById(id);
            PrintOrder(order);
            Console.ReadKey();
        }
        public void ViewCustomerOrders()
        {
            Console.WriteLine("Enter customer id");
            int customerId = int.Parse(Console.ReadLine());
            List<OrderModel> orders = orderService.GetOrdersByCustomers(customerId);
            foreach (OrderModel order in orders)
            {
                PrintOrder(order);
            }
            Console.ReadKey();

        }
        public void DisplayAll()
        {
            List<OrderModel> orders = orderService.GetAllOrders();
            foreach(OrderModel order in orders)
            {
                PrintOrder(order);
            }
            Console.ReadKey();
        }
        public void CancelOrder()
        {
            Console.WriteLine("Enter order id");
            int id = int.Parse(Console.ReadLine());
            OrderModel order = orderService.SearchById(id);
            foreach(OrderItemModel item in order.GetItems())
            {
                productService.RestockProduct(item.GetProduct().GetName(),item.GetQuantity());
            }
            orderService.DeleteOrder(id);
            Console.WriteLine("Order is cancelled and stock is restored");
            Console.ReadKey();
        }
        public void PrintOrder(OrderModel order)
        {
            Console.WriteLine("Order ID: " + order.getId() + " Date: " + order.GetCustomer().GetId() + ")");
            foreach(OrderItemModel item in order.GetItems())
            {
                Console.WriteLine(" " + item.GetProduct().GetName() + " x " + item.GetQuantity() + " at " + item.GetPrice() + " = " + item.GetTotal());
            }
            Console.WriteLine("Total: " + order.GetTotal());
            Console.WriteLine("----------------------------");
        }
        public string OrderMenu()
        {
            Console.WriteLine("=======================");
            Console.WriteLine("Order Management System");
            Console.WriteLine("=======================");
            Console.WriteLine("1. Place Order");
            Console.WriteLine("2. Search order by id ");
            Console.WriteLine("3. View orders of a customer");
            Console.WriteLine("4. Display All orders");
            Console.WriteLine("5. Cancel order");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("6. Back");
            Console.ForegroundColor = ConsoleColor.White;
            string option = Console.ReadLine();
            return option;
        }
    }
}
