using System;

namespace intalogi.Models
{
    public class JenisBarang
    {
        public Guid Id {get; set;}
        public string Nama {get; set;}
        public string Deskripsi { get; set;}
        
        public ICollection<Barang> Barangs { get; set;}
    }
}
