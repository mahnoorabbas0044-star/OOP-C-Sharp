using System;
using System.Collections.Generic;
using System.Text;

namespace FirstDesktopApp.Customer
{
    internal class CustomerModel
    {
            public int Id;
            public string Name;
            public string Phone;
            public string Address;

            public CustomerModel() { }

            public CustomerModel(int id, string name, string phone, string address)
            {
                Id = id;
                Name = name;
                Phone = phone;
                Address = address;
            }

            public override string ToString()
            {
                return $"{Id},{Name},{Phone},{Address}";
            }

        
    }
}

