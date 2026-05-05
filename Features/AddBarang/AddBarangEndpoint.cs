using intalogi.Models;
using intalogi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace intalogi.Features.AddBarang
{
    public static class AddBarangEndpoint
    {
        public static void MapEndpoint (this IEndpointRouteBuilder app)
        {
            app.MapPost("/barangs", async([FromBody]Barang dto, IRepository _repo, CancellationToken ct ) =>
            {
                await _repo.AddBarang(dto);
                return Results.Created();
            });
        }
    }
}
