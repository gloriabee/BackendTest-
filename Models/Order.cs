using System;

namespace StoreApp.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public DateTime OrderedOn { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; } // unit price at order time

        // Navigation properties
        public Customer? Customer { get; set; }
        public Product? Product { get; set; }
    }
}