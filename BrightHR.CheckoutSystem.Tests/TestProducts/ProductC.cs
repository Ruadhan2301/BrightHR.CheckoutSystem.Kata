using BrightHR.CheckoutSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrightHR.CheckoutSystem.Tests.TestProducts
{
    internal class ProductC : Product
    {
        public ProductC()
        {
            SKU = "C";
            Name = "Product C";
            Price = 20;
        }
    }
}
