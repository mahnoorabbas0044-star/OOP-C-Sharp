using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP_Project_1.Product;
using OOP_Project_1.Customer;
using OOP_Project_1.Order;

namespace OOP_Project_1
{
    internal class Shop
    {
        //class for driver code
        public void Start()
        {
            while (true)
            {
                Console.Clear();
                string option = MainMenu();
                if (option == "1")
                {
                    ProductUI productUI = new ProductUI();
                    productUI.ProductDriver();
                }
                else if (option == "2")
                {
                    CustomerUI customerUI = new CustomerUI();
                    customerUI.CustomerDriver();
                }
                else if (option == "3")
                {
                    OrderUI orderUI = new OrderUI();
                    orderUI.OrderDriver();
                }
                else if (option == "4")
                {
                    OrderUI orderUI = new OrderUI();
                    orderUI.DisplayAll();
                }
                else if (option == "5")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Wrong option is selected /n Press any key to continue");
                    Console.ReadKey(true);
                }
            }
        }
        public string MainMenu()
        {
            Console.WriteLine("=============================");
            Console.WriteLine("Fruit Stall Management System");
            Console.WriteLine("=============================");
            Console.WriteLine("1 To Product Management");
            Console.WriteLine("2 To Customer Managemnt");
            Console.WriteLine("3 To Order Managemnt");
            Console.WriteLine("4 View Order History");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("5 Exit");
            Console.ForegroundColor = ConsoleColor.White;
            string option = Console.ReadLine();
            return option;


        }
    }
}
