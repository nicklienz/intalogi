using System;

namespace intalogi.Models
{
    public class Barang
    {
        public Guid Id { get; set; }
        public string Nama { get; set; }
        public decimal Harga { get ; set; }

        
        public Guid JenisBarangId { get; set; }
        public JenisBarang JenisBarang { get; set; }        

        public ICollection<OrderItem> OrderItems { get; set;}
    }
}
