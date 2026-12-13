using System;
using System.Collections.Generic;

namespace FirstDesktopApp.Product
{
    internal class ProductService
    {
        private readonly ProductRepoDB _repository;

        public ProductService()
        {
            _repository = new ProductRepoDB();
        }

        public List<ProductModel> GetAllData()
        {
            return _repository.GetAll();
        }

        public bool SaveProduct(ProductModel product)
        {
            if (_repository.Find(product.Name) != null)
            {
                return false;
            }
            return _repository.Create(product);
        }

        public ProductModel SearchByName(string name)
        {
            return _repository.Find(name);
        }

        public bool UpdateProductPrice(string name, float SalePrice)
        {
            ProductModel product = _repository.Find(name);
            if (product == null)
            {
                return false;
            }
            product.SalePrice = SalePrice;
            return _repository.Update(product);
        }

        public bool DeleteProduct(string name)
        {
            return _repository.Delete(name);
        }

        public ProductModel GetCheapest()
        {
            ProductModel cheapest = null;
            foreach (ProductModel product in _repository.GetAll())
            {
                if (cheapest == null || product.GetFinalPrice() < cheapest.GetFinalPrice())
                {
                    cheapest = product;
                }
            }
            return cheapest;
        }

        public ProductModel GetMostExpensive()
        {
            ProductModel expensive = null;
            foreach (ProductModel product in _repository.GetAll())
            {
                if (expensive == null || product.GetFinalPrice() > expensive.GetFinalPrice())
                {
                    expensive = product;
                }
            }
            return expensive;
        }

        public List<ProductModel> SortbyPrice()
        {
            List<ProductModel> products = _repository.GetAll();
            for (int i = 0; i < products.Count - 1; i++)
            {
                for (int j = 0; j < products.Count - 1 - i; j++)
                {
                    if (products[j].GetFinalPrice() > products[j + 1].GetFinalPrice())
                    {
                        ProductModel temp = products[j];
                        products[j] = products[j + 1];
                        products[j + 1] = temp;
                    }
                }
            }
            return products;
        }

        public List<ProductModel> SortByName()
        {
            List<ProductModel> products = _repository.GetAll();
            for (int i = 0; i < products.Count - 1; i++)
            {
                for (int j = 0; j < products.Count - 1 - i; j++)
                {
                    if (products[j].Name.CompareTo(products[j + 1].Name) > 0)
                    {
                        ProductModel temp = products[j];
                        products[j] = products[j + 1];
                        products[j + 1] = temp;
                    }
                }
            }
            return products;
        }

        public bool ReduceStock(string name, int quantity)
        {
            if (quantity <= 0)
            {
                return false;
            }
            ProductModel product = _repository.Find(name);
            if (product == null || product.Stock < quantity)
            {
                return false;
            }
            product.Stock = product.Stock - quantity;
            return _repository.Update(product);
        }

        public bool RestockProduct(string name, int quantity)
        {
            if (quantity <= 0)
            {
                return false;
            }
            ProductModel product = _repository.Find(name);
            if (product == null)
            {
                return false;
            }
            product.Stock = product.Stock + quantity;
            return _repository.Update(product);
        }
    }
}