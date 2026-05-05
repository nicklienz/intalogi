using System;
using intalogi.Repositories;

namespace intalogi.Features.GetJenisBarang
{
    public static class GetJenisBarangEndpoint
    {
        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/jenis-barang/barang", async( IRepository repo, CancellationToken ct) =>
            {
                var result = await repo.GetJenisBarang(ct);
                return result;
            });
        }
    }
}
