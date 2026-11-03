using OOP_Project_1.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Project_1.Order
{
    internal class OrderItemModel
    {
        private ProductModel product;
        private int quantity;
        private float price;
        public OrderItemModel(ProductModel product,int quantity,float price)
        {
            this.product = product;
            this.quantity = quantity;
            this.price = price;
        }
        public ProductModel GetProduct() { return this.product; }
        public int GetQuantity() { return this.quantity; }
        public float GetPrice() { return this.price; }
        public float GetTotal()
        {
            return this.price * this.quantity;
        }
        public override string ToString() 
        {
            return product.GetName() + "," + quantity + "," + price;
        }

    }
}
