using System;

namespace intalogi.Features.GetOrdersByDate
{
    public record  GetOrdersByDateResponse (string NomorOrder, string NamaPelanggan, decimal NilaiPenjuallan);
}
