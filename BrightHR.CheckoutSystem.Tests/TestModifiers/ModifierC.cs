using System;
using System.Collections.Generic;
using System.Text;
using BrightHR.CheckoutSystem.Models;

namespace BrightHR.CheckoutSystem.Tests.TestModifiers
{
    internal class ModifierC : Modifier
    {
        public ModifierC()
        {
            sku = "A";
            dealQuantity = 4;
            dealPrice = 110; // 50 * 4 = 200, so this is a discount of 90
        }
    }
}
