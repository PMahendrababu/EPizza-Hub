using System;
using System.Collections.Generic;
using System.Text;

namespace EPizza.Domain.Models
{
    public class OrderDomain
    {
        public string OrderId { get; set; }
        public string Street { get; set; }
        public string ZipCode { get; set; }
        public string City { get; set; }
        public string Locality { get; set; }
        public string PhoneNumber { get; set; }

        public string PaymentId { get; set; }

        public int UserId {  get; set; }

        public List<OrderItemDomain> OrderItems { get; set; }
    }
}
