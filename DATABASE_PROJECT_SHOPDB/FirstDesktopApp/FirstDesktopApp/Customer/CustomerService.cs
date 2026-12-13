using System;
using System.Collections.Generic;
using System.Text;

namespace FirstDesktopApp.Customer
{
    internal class CustomerService
    {
        private readonly CustomerRepoDB _repository;

            public CustomerService()
            {
                _repository = new CustomerRepoDB();
            }

            public List<CustomerModel> GetAllData()
            {
                return _repository.GetAll();
            }
            public bool SaveCustomer(CustomerModel customer)
            {
                if (_repository.PhoneExists(customer.Phone))
                {
                    return false;
                }
                bool check = _repository.Create(customer);
                if (check == true)
                {
                    return true;
                }
                return false;
            }
            public CustomerModel SearchById(int id)
            {
                CustomerModel customer = _repository.Find(id);
                return customer;
            }

            public List<CustomerModel> SearchByName(string name)
            {
                return _repository.FindByName(name);
            }

            public bool UpdateCustomer(int id, string name, string phone, string address)
            {
                CustomerModel customer = _repository.Find(id);
                if (customer == null)
                {
                    return false;
                }

                customer.Name = name;
                customer.Phone = phone;
                customer.Address = address;

                bool check = _repository.Update(customer);
                if (check == true)
                {
                    return true;
                }
                return false;
            }

            public bool DeleteCustomer(int id)
            {
                bool check = _repository.Delete(id);
                if (check == true)
                {
                    return true;
                }
                return false;
            }

        
    }
}

