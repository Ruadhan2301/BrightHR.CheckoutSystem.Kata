using System;
using System.Collections.Generic;
using System.Text;

namespace BrightHR.CheckoutSystem.Models
{
    // This class represents a product in the checkout system.
    // A product comprises an SKU (Stock Keeping Unit), a name, and a price.
    internal class Product
    {
        public string SKU { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
