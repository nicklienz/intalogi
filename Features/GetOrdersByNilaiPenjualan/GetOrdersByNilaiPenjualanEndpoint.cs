using System;
using intalogi.Repositories;

namespace intalogi.Features.GetOrdersByNilaiPenjualan
{
    public static class GetOrdersByNilaiPenjualanEndpoint
    {
        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/orders/nilai-penjualan", async(decimal NilaiPenjualan, IRepository repo, CancellationToken ct) =>
            {
                var result = await repo.GetOrdersByNilaiPenjualan(NilaiPenjualan, ct);
                return result;
            });
        }
    }
}
