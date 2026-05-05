using System;

namespace intalogi.Models
{
    public class OrderItem
    {
        public Guid Id {get; set; }
        public int Jumlah { get; set; }
        public Guid OrderId { get; set; }
        public Order Order { get; set; }

        public Guid BarangId { get; set; }
        public Barang Barang { get; set; }
    }
}
