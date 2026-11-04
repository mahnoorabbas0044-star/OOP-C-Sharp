using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Project_1.Product
{
    internal class ProductModel
    {
        private string name;
        private string description;
        private float purchasePrice;
        private float salePrice;
        private float discount;
        private int stock;
        private string category;

        public ProductModel(string name, string desc, float pprice,float salePrice,float discount,int stock,string category)
        {
            this.name = name;
            this.description = desc;
            this.purchasePrice = pprice;
            this.salePrice = salePrice;
            this.discount = discount;
            this.stock = stock;
            this.category = category;
        }
        public void SetName(string name)
        {
            this.name = name;
        }
        public string GetName() { return this.name; }
        public void SetDescription(string description) { this.description = description; }
        public string GetDescription() { return this.description; }
        public void SetPurchasePrice(float price) { this.purchasePrice = price; }
        public float GetPurchasePrice() { return this.purchasePrice; }
        public void SetSalePrice(float price) { this.salePrice = price; }
        public float GetSalePrice() { return this.salePrice - discount; }
        public float GetDiscount() { return this.discount; }
        public void SetStock(int stock) { this.stock = stock; }
        public int GetStock() { return stock; }
        public void AddStock(int quantity) { this.stock = this.stock + quantity; }
        public string GetCategory() { return this.category; }
        public void SetCategory(string category) { this.category = category; }

        public override string ToString()
        {
            return $"{name},{description},{purchasePrice},{salePrice},{discount},{stock},{category}";
        }

    }
}
