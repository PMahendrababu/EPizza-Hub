using System;
using System.Collections.Generic;
using System.Text;

namespace EPizza.Domain.Models
{
    public class OrderItemDomain
    {
        public int ItemId { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal Total { get; set; }
    }
}
