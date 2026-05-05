using System;
using intalogi.Repositories;

namespace intalogi.Features.GetOrdersByBarang
{
    public static class GetOrdersByBarangEndpoint
    {
        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/orders/barang", async(IRepository repo, CancellationToken ct) =>
            {
                var result = await repo.GetOrdersByBarang(ct);
                return result;
            });
        }
    }
}
