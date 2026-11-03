using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Project_1.Customer
{
    internal class CustomerUI
    {
        CustomerService service = new CustomerService();
        public void CustomerDriver()
        {
            while (true)
            {
                string option = CustomerMenu();
                if (option == "1")
                {
                    AddCustomer();
                }
                else if (option == "2")
                {
                    UpdateCustomer();
                }
                else if (option == "3")
                {
                    SearchCustomer();
                }
                else if (option == "4")
                {
                    DisplayAll();
                }
                else if (option == "5")
                {
                    DeleteCustomer();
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
        public void AddCustomer()
        {
            CustomerModel customer = TakeInput();
            service.SaveCustomer(customer);
            Console.WriteLine("Customer is added ");
            Console.ReadKey();
        }
        public void UpdateCustomer()
        {
            Console.WriteLine("Enter id of customer you need to update");
            int id = int.Parse(Console.ReadLine());
            CustomerModel customer = service.SearchById(id);
            if(customer != null)
            {
                Console.WriteLine("Enter new name : ");
                string name = Console.ReadLine();
                Console.WriteLine("Enter new phone number : ");
                string phone = Console.ReadLine();
                Console.WriteLine("Enter new address : ");
                string address = Console.ReadLine();
                service.UpdateCustomer(id, name, phone, address);
                Console.WriteLine("Customer is updated ");
            }
            else
            {
                Console.WriteLine("Customer could not be found");
            }
            Console.ReadKey();
        }
        public void SearchCustomer()
        {
            Console.WriteLine("Enter customer name to search");
            string name = Console.ReadLine();
            List<CustomerModel> customers = service.SearchByName(name);
            if(customers.Count > 0)
            {
                foreach(CustomerModel customer in customers)
                {
                    Console.WriteLine(customer.ToString());
                }
            }
            else
            {
                Console.WriteLine("Customer could not be found "); 
            }
            Console.ReadKey();
        }
        public void DisplayAll()
        {
            List<CustomerModel> customers = service.GetAllData();
            foreach (CustomerModel customer in customers)
            {
                Console.WriteLine(customer.ToString());
            }
            Console.ReadKey();
        }
        public void DeleteCustomer()
        {
            Console.WriteLine("Enter customer id");
            int id = int.Parse(Console.ReadLine());
            service.DeleteCustomer(id);
            Console.WriteLine("Customer is deleted");
            Console.ReadKey();
        }
        public CustomerModel TakeInput()
        {
            Console.WriteLine("Enter customer name");
            string name = Console.ReadLine();
            Console.WriteLine("Enter customer phone number");
            string phone= Console.ReadLine();
            Console.WriteLine("Enter customer address");
            string address= Console.ReadLine();
            CustomerModel customer = new CustomerModel(0, name, phone, address);
            return customer;
        }
        public string CustomerMenu()
        {
            Console.WriteLine("==========================");
            Console.WriteLine("Customer Management System");
            Console.WriteLine("==========================");
            Console.WriteLine("1. Add Customer");
            Console.WriteLine("2. Update Customer");
            Console.WriteLine("3. Search Customer");
            Console.WriteLine("4. Display All Customers");
            Console.WriteLine("5. Delete Customer");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("6. Exit");
            Console.ForegroundColor = ConsoleColor.White;
            string option = Console.ReadLine();
            return option;
        }
    }
}
