using System;
using System.Collections.Generic;
using System.Text;
using BrightHR.CheckoutSystem.Models;

namespace BrightHR.CheckoutSystem.Tests.TestModifiers
{
    internal class ModifierB : Modifier
    {
        public ModifierB()
        {
            sku = "B";
            dealQuantity = 2;
            dealPrice = 45;
        }
    }
}
