using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DATABASE_PROJECT_SHOPDB.Product
{
    internal class Product_Service
    {
        private readonly Product_RepoDB _repository;

            public Product_Service()
            {
                _repository = new Product_RepoDB();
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
                bool check = _repository.Create(product);
                if (check == true)
                {
                    return true;
                }
                return false;
            }

            public ProductModel SearchByName(string name)
            {
                ProductModel product = _repository.Find(name);
                return product;
            }

            public bool UpdateProductPrice(string name, float SalePrice)
            {
                ProductModel product = _repository.Find(name);
                if (product == null)
                {
                    return false;
                }

                product.SalePrice = SalePrice;

                bool check = _repository.Update(product);
                if (check == true)
                {
                    return true;
                }
                return false;
            }

            public bool DeleteProduct(string name)
            {
                bool check = _repository.Delete(name);
                if (check == true)
                {
                    return true;
                }
                return false;
            }

            public ProductModel GetCheapest()
            {
                List<ProductModel> products = _repository.GetAll();
                ProductModel cheapest = null;
                foreach (ProductModel product in products)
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
                List<ProductModel> products = _repository.GetAll();
                ProductModel expensive = null;
                foreach (ProductModel product in products)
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

        public bool ReduceStock(string name, int quantity)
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
                if (product.Stock < quantity)
                {
                    return false;
                }

                product.Stock = product.Stock - quantity;

                bool check = _repository.Update(product);
                if (check == true)
                {
                    return true;
                }
                return false;
            }
        
    }
}

