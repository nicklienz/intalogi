using System;
using intalogi.Models;
using intalogi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace intalogi.Features.AddPelanggan
{
    public static class AddPelangganEndpoint
    {
        public static void MapEndpoint (this IEndpointRouteBuilder app)
        {
            app.MapPost("/pelanggans", async([FromBody]Pelanggan dto, IRepository _repo, CancellationToken ct ) =>
            {
                await _repo.AddPelanggan(dto);
                return Results.Created();
            });
        }
    }
}
