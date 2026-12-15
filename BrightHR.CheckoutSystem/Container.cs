using BrightHR.CheckoutSystem.Models;
using BrightHR.CheckoutSystem.Exceptions;

namespace BrightHR.CheckoutSystem
{
    public sealed class Container
    {
        private readonly List<Product> _products = new List<Product>();
        private readonly List<Modifier> _modifiers = new List<Modifier>();

        private readonly List<Product> _scannedProducts = new List<Product>();

        public void Scan(string sku)
        {
            var product = _products.FirstOrDefault(p => p.SKU == sku);
            if (product != null)
            {
                _scannedProducts.Add(product);
            }
            else
            {
                throw new ProductNotFoundException();
            }
        }

        public void PopulateProducts(List<Product> products)
        {
            _products.AddRange(products);
        }

        public void AddProduct(Product product)
        {
            _products.Add(product);
        }

        public void AddModifier(Modifier modifier)
        {
            _modifiers.Add(modifier);
        }

        public int GetProductCount()
        {
            return _products.Count;
        }

        public List<Product> GetProducts()
        {
            return _products;
        }

        public List<Product> GetScannedProducts()
        {
            return _scannedProducts;
        }

        public decimal GetTotalPrice()
        {
            if(_products.Count == 0)
            {
                throw new NoProductsException();
            }

            if (_scannedProducts.Count == 0)
            {
                throw new NoScannedProductsException();
            }

            // Build a list of products and their quantities as a dictionary
            var productQuantities = new Dictionary<Product, int>();
            foreach (var product in _scannedProducts)
            {
                if (productQuantities.ContainsKey(product))
                {
                    productQuantities[product]++;
                }
                else
                {
                    productQuantities[product] = 1;
                }
            }

            // Apply modifiers and calculate the total price
            decimal totalPrice = 0;
            foreach (var kvp in productQuantities)
            {
                var product = kvp.Key;
                var quantity = kvp.Value;

                //Order the modifiers by dealQuantity in descending order to apply the best deal first
                _modifiers.Sort((m1, m2) => m2.dealQuantity.CompareTo(m1.dealQuantity));

                // Check if any modifier applies to this product
                var applicableModifier = _modifiers.FirstOrDefault(m => m.sku.Contains(product.SKU));
                if (applicableModifier != null && quantity >= applicableModifier.dealQuantity)
                {
                    // Calculate the price with the modifier applied
                    var fullDeals = quantity / applicableModifier.dealQuantity;
                    var remainingItems = quantity % applicableModifier.dealQuantity;
                    totalPrice += fullDeals * applicableModifier.dealPrice + remainingItems * product.Price;
                }
                else
                {
                    // No modifier applies, use the regular price
                    totalPrice += quantity * product.Price;
                }
            }

            return totalPrice;
        }

    }
}
