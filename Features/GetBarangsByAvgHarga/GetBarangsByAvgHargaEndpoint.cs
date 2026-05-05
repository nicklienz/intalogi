using intalogi.Repositories;

namespace intalogi.Features.GetBarangsByAvgHarga
{
    public static class GetBarangsByAvgHargaEndpoint
    {
        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/barangs/avg-harga", async( IRepository repo, CancellationToken ct) =>
            {
                var result = await repo.GetBarangsByAvgHarga(ct);
                return result;
            });
        }
    }
}
