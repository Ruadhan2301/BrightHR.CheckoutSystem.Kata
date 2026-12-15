using BrightHR.CheckoutSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrightHR.CheckoutSystem.Tests.TestProducts
{
    internal class ProductB : Product
    {
        public ProductB()
        {
            SKU = "B";
            Name = "Product B";
            Price = 30;
        }
    }
}
