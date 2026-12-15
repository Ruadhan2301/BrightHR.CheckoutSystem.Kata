using System;
using System.Collections.Generic;
using System.Text;

namespace BrightHR.CheckoutSystem.Exceptions
{
    public class NoProductsException : Exception
    {
        public NoProductsException() : base("No products available") { }
    }
}
