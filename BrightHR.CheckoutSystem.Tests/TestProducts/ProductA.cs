using BrightHR.CheckoutSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrightHR.CheckoutSystem.Tests.TestProducts
{
    internal class ProductA : Product
    {
        public ProductA()
        {
            SKU = "A";
            Name = "Product A";
            Price = 50;
        }
    }
}
