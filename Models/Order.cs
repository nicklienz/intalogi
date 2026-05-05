using System;

namespace intalogi.Models
{
    public class Order
    {
        public Guid Id { get; set; }
        public DateOnly TanggalOrder { get; set;}
        public string NomorOrder { get; set; }

        public Guid PelangganId { get; set; }
        public Pelanggan Pelanggan { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
