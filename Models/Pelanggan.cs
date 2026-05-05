using System;

namespace intalogi.Models
{
    public class Pelanggan
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Alamat { get; set; }
        public string Kota { get; set; }
        public string Propinsi { get; set; }
        public ICollection<Order> Orders { get; set; }
    }
}
