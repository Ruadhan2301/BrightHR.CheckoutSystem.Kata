using System;
using System.Collections.Generic;
using System.Text;

namespace BrightHR.CheckoutSystem.Exceptions
{
    public class ProductNotFoundException : Exception
    {
        public ProductNotFoundException() : base("Unable to find scanned product by sku") { }
    }
}
