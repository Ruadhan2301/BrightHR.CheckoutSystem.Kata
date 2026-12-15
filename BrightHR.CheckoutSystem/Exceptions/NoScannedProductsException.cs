using System;
using System.Collections.Generic;
using System.Text;

namespace BrightHR.CheckoutSystem.Exceptions
{
    public class NoScannedProductsException : Exception
    {
        public NoScannedProductsException() : base("No products scanned") { }
    }
}
