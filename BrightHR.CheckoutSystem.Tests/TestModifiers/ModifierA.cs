using System;
using System.Collections.Generic;
using System.Text;
using BrightHR.CheckoutSystem.Models;

namespace BrightHR.CheckoutSystem.Tests.TestModifiers
{
    internal class ModifierA : Modifier
    {
        public ModifierA()
        {
            sku = "A";
            dealQuantity = 3;
            dealPrice = 130;
        }
    }
}
