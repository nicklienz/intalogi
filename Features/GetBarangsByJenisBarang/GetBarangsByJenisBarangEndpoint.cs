using System;
using intalogi.Models;
using intalogi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace intalogi.Features.GetBarangsByJenisBarang
{
    public static class GetBarangsByJenisBarangEndpoint
    {
        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/barangs/jenis-barang", async([FromQuery]Guid JenisBarangId, IRepository repo, CancellationToken ct) =>
            {
                var result = await repo.GetBarangsByJenisBarang(JenisBarangId, ct);
                return result;
            });
        }
    }
}
