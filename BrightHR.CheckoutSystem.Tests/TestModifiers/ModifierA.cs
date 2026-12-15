using System;
using System.Collections.Generic;
using System.Text;
using BrightHR.CheckoutSystem.Models;

namespace BrightHR.CheckoutSystem.Tests.TestModifiers
{
    internal class ModifierA : ModifierFixed
    {
        public ModifierA()
        {
            sku = new string[] { "A" };
            dealQuantity = 3;
            dealPrice = 130;
        }
    }
}
