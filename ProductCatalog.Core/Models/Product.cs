using System;
using System.Collections.Generic;
using System.Text;

namespace ProductCatalog.Core.Models
{
    public class Product
    {
        public string ID { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string Unit { get; set; } = string.Empty;
    }
}
