using System;
using intalogi.Repositories;

namespace intalogi.Features.GetOrdersByJenisBarang
{
    public static class GetOrdersByJenisBarangEndpoint
    {
        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/orders/jenis-barang", async(IRepository repo, CancellationToken ct) =>
            {
                var result = await repo.GetSalesByJenisBarang(ct);
                return result;
            });
        }
    }
}
