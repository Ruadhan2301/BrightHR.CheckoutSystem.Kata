using System;
using System.Collections.Generic;
using System.Text;
using BrightHR.CheckoutSystem.Models;

namespace BrightHR.CheckoutSystem.Tests.TestModifiers
{
    internal class ModifierD : ModifierPercentage
    {
        public ModifierD()
        {
            sku = new string[] { "A" };
            dealQuantity = 1;
            dealPrice = 10; //10% discount
        }
    }
}
