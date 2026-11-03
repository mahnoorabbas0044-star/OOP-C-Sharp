using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Project_1.Customer
{
    internal class CustomerRepo
    {
            private readonly string file = "customer.txt";
            public CustomerRepo() { }
            public void SaveInFile(CustomerModel customer)
            {
                using (StreamWriter stream = new StreamWriter(file, true))
                {
                    stream.WriteLine(customer.ToString());
                }
            }
            public void SaveAllDataIntoFile(List<CustomerModel> customers)
            {
                File.WriteAllText(file, "");
                foreach (CustomerModel customer in customers)
                {
                    SaveInFile(customer);
                }
            }
            public List<CustomerModel> GetCustomersFromFile()
            {
                List<CustomerModel> customersList = new List<CustomerModel>();
                if (!File.Exists(file))
                {
                   return customersList;
                }
                using (StreamReader stream = new StreamReader(file))
                {
                    string line = "";
                    while ((line = stream.ReadLine()) != null)
                    {
                        string[] parts = line.Split(',');
                        int id = int.Parse(parts[0]);
                        string name = parts[1];
                        string phone = parts[2];
                        string address = parts[3];

                        CustomerModel customer = new CustomerModel(id, name, phone, address);
                        customersList.Add(customer);
                    }
                }
                return customersList;
            }
      }
}

