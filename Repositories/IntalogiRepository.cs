using intalogi.Data;
using intalogi.Features.AddOrder;
using intalogi.Features.GetBarangsByAvgHarga;
using intalogi.Features.GetBarangsByJenisBarang;
using intalogi.Features.GetJenisBarang;
using intalogi.Features.GetOrdersByBarang;
using intalogi.Features.GetOrdersByDate;
using intalogi.Features.GetOrdersByJenisBarang;
using intalogi.Features.GetOrdersByNilaiPenjualan;
using intalogi.Models;
using Microsoft.EntityFrameworkCore;

namespace intalogi.Repositories
{
    public class IntalogiRepository(AppDbContext _context) : IRepository
    {
        public async Task AddBarang(Barang barang)
        {
            Barang newBarang = new Barang
            {
                Nama = barang.Nama,
                JenisBarangId = barang.JenisBarangId,
                Harga = barang.Harga
            };
            await _context.AddAsync(newBarang);
            await _context.SaveChangesAsync();
        }

        public async Task AddJenisBarang(JenisBarang jenisBarang)
        {
            JenisBarang newJenisBarang = new JenisBarang
            {
                Nama = jenisBarang.Nama,
                Deskripsi = jenisBarang.Deskripsi
            };
            await _context.AddAsync(newJenisBarang);
            await _context.SaveChangesAsync();
        }

        public async Task AddOrderWithItems(AddOrderDto order)
        {
            var newOrder = new Order
            {
                PelangganId = order.PelangganId,
                TanggalOrder = DateOnly.FromDateTime(DateTime.UtcNow),
                NomorOrder = order.PelangganId+"-"+DateTime.UtcNow.ToString()
            };
            foreach (OrderItem oi in order.OrderItems)
            {
                newOrder.OrderItems.Add(new OrderItem
                {
                    OrderId =newOrder.Id,
                    BarangId = oi.BarangId,
                    Jumlah = oi.Jumlah
                });
            };

            await _context.AddAsync(newOrder);
            await _context.SaveChangesAsync();
        }

        public async Task AddPelanggan(Pelanggan pelanggan)
        {
            Pelanggan newPelanggan = new Pelanggan
            {
                Name = pelanggan.Name,
                Alamat = pelanggan.Alamat,
                Kota = pelanggan.Kota,
                Propinsi = pelanggan.Propinsi
            };
            await _context.AddAsync(newPelanggan);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<GetBarangsByAvgHargaResponse>> GetBarangsByAvgHarga(CancellationToken ct = default)
        {
            decimal avgHarga =await _context.Barangs.AverageAsync(b => b.Harga, ct);
            List<GetBarangsByAvgHargaResponse> result = await _context.Barangs.Where(x => x.Harga > avgHarga)
                .Select(b =>  new GetBarangsByAvgHargaResponse(b.Nama,b.Harga))
                .ToListAsync(ct);
            
            return result;
        }

        public async Task<IEnumerable<GetBarangsByJenisBarangResponse>> GetBarangsByJenisBarang(Guid? JenisBarangId, CancellationToken ct = default)
        {
            List<GetBarangsByJenisBarangResponse> result = await _context.Barangs
                .Where(b => b.JenisBarangId == JenisBarangId)
                .Select(b => new GetBarangsByJenisBarangResponse( b.JenisBarang.Nama, b.Nama))
                .ToListAsync();
            
            return result;

        }

        public async Task<IEnumerable<GetJenisBarangResponse>> GetJenisBarang(CancellationToken ct = default)
        {
            List<GetJenisBarangResponse> result = await _context.Barangs
                .Select(b => new GetJenisBarangResponse(b.JenisBarangId, b.JenisBarang.Nama, b.Id, b.Nama))
                .ToListAsync();
            
            return result;            
        }

        public async Task<IEnumerable<GetOrdersByBarangResponse>> GetOrdersByBarang(CancellationToken ct = default)
        {
            var result = await _context.Barangs
                .Select(b => new GetOrdersByBarangResponse(
                    b.Nama, b.OrderItems.Sum(oi => oi.Jumlah * b.Harga)
                ))
                .ToListAsync(ct);

            return result;
        }

        public async Task<IEnumerable<GetOrdersByNilaiPenjualanResponse>> GetOrdersByNilaiPenjualan(decimal NilaiPenjualan, CancellationToken ct = default)
        {

            List<GetOrdersByNilaiPenjualanResponse> result = await _context.Orders
                .Where(o => o.OrderItems.Sum(oi => oi.Jumlah * oi.Barang.Harga) > NilaiPenjualan)
                .Select(o => new GetOrdersByNilaiPenjualanResponse(o.Pelanggan.Name, o.NomorOrder, o.OrderItems.Sum(oi => oi.Jumlah * oi.Barang.Harga)))
                .ToListAsync();
            return result;            
        }

        public async Task<IEnumerable<GetOrdersByDateResponse>> GetSalesByDateResponse(DateOnly dateFilter, CancellationToken ct = default)
        {
            List<GetOrdersByDateResponse> result = await _context.Orders
                .Where(o => o.TanggalOrder < dateFilter)
                .Select(o => new GetOrdersByDateResponse(o.NomorOrder, o.Pelanggan.Name, o.OrderItems.Sum(oi => oi.Jumlah * oi.Barang.Harga)))
                .ToListAsync();
            return result;
        }

        public async Task<IEnumerable<GetOrdersByJenisBarangResponse>> GetSalesByJenisBarang(CancellationToken ct = default)
        {
            var result = await _context.Orders
                .SelectMany(o => o.OrderItems) 
                .GroupBy(oi => oi.Barang.JenisBarang.Nama) 
                .Select(g => new GetOrdersByJenisBarangResponse(
                    g.Key, 
                    g.Sum(oi => oi.Jumlah * oi.Barang.Harga)
                ))
                .ToListAsync(ct);

            return result;
        }
    }
}
