using System;

namespace intalogi.Features.GetOrdersByNilaiPenjualan
{
    public record GetOrdersByNilaiPenjualanResponse (string NamaPelanggan, string NomorOrder, decimal NilaiPenjuallan);
}
