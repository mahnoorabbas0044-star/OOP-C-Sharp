using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Project_1.Customer
{
    internal class CustomerService
    {
            private CustomerRepo repo = new CustomerRepo();
            public CustomerService() { }
            public List<CustomerModel> GetAllData()
            {
                return repo.GetCustomersFromFile();
            }
            private int GetNextId()
            {
                int highest = 0;
                foreach (CustomerModel customer in repo.GetCustomersFromFile())
                {
                    if (customer.GetId() > highest)
                    {
                        highest = customer.GetId();
                    }
                }
                return highest + 1;
            }
            public bool SaveCustomer(CustomerModel customer)
            {
                foreach (CustomerModel c in repo.GetCustomersFromFile())
                {
                    if (c.GetPhone() == customer.GetPhone())
                    {
                        return false;
                    }
                }
                customer.SetId(GetNextId());
                repo.SaveInFile(customer);
                return true;
            }
            public CustomerModel SearchById(int id)
            {
                foreach (CustomerModel customer in repo.GetCustomersFromFile())
                {
                    if (customer.GetId() == id)
                    {
                        return customer;
                    }
                }
                return null;
            }
            public List<CustomerModel> SearchByName(string name)
            {
                List<CustomerModel> found = new List<CustomerModel>();

                foreach (CustomerModel customer in repo.GetCustomersFromFile())
                {
                    if (customer.GetName() == name)
                    {
                        found.Add(customer);
                    }
                }
                return found;
            }
            public bool UpdateCustomer(int id, string name, string phone, string address)
            {
                List<CustomerModel> customers = repo.GetCustomersFromFile();
                foreach (CustomerModel customer in customers)
                {
                    if (customer.GetId() == id)
                    {
                        customer.SetName(name);
                        customer.SetPhone(phone);
                        customer.SetAddress(address);
                        repo.SaveAllDataIntoFile(customers);
                        return true;
                    }
                }
                return false;
            }
            public bool DeleteCustomer(int id)
            {
                List<CustomerModel> customers = repo.GetCustomersFromFile();
                int count = 0;
                foreach (CustomerModel customer in customers)
                {
                    if (customer.GetId() == id)
                    {
                        customers.RemoveAt(count);
                        repo.SaveAllDataIntoFile(customers);
                        return true;
                    }
                    count++;
                }
                return false;
            }
    }
}

