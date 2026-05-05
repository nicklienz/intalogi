using intalogi.Features.AddOrder;
using intalogi.Features.GetBarangsByAvgHarga;
using intalogi.Features.GetBarangsByJenisBarang;
using intalogi.Features.GetJenisBarang;
using intalogi.Features.GetOrdersByBarang;
using intalogi.Features.GetOrdersByDate;
using intalogi.Features.GetOrdersByJenisBarang;
using intalogi.Features.GetOrdersByNilaiPenjualan;
using intalogi.Models;

namespace intalogi.Repositories
{
    public interface IRepository
    {
        Task AddPelanggan (Pelanggan pelanggan);
        Task AddOrderWithItems (AddOrderDto order);
        Task AddJenisBarang(JenisBarang jenisBarang);
        Task AddBarang(Barang barang);
        Task<IEnumerable<GetOrdersByDateResponse>> GetSalesByDateResponse (DateOnly dateFilter, CancellationToken ct = default!);
        Task<IEnumerable<GetOrdersByJenisBarangResponse>> GetSalesByJenisBarang (CancellationToken ct=default!);
        Task<IEnumerable<GetOrdersByBarangResponse>> GetOrdersByBarang(CancellationToken ct = default!);
        Task<IEnumerable<GetBarangsByAvgHargaResponse>> GetBarangsByAvgHarga(CancellationToken ct= default!);
        Task<IEnumerable<GetOrdersByNilaiPenjualanResponse>> GetOrdersByNilaiPenjualan(decimal NilaiPenjualan, CancellationToken ct=default!);
        Task<IEnumerable<GetBarangsByJenisBarangResponse>> GetBarangsByJenisBarang (Guid? JenisBarangId, CancellationToken ct=default);
        Task<IEnumerable<GetJenisBarangResponse>> GetJenisBarang (CancellationToken ct=default!); 

    }
}
