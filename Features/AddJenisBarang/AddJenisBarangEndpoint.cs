using System;
using intalogi.Models;
using intalogi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace intalogi.Features.AddJenisBarang
{
    public static class AddJenisBarangEndpoint
    {
        public static void MapEndpoint (this IEndpointRouteBuilder app)
        {
            app.MapPost("/jenisbarangs", async([FromBody]JenisBarang dto, IRepository _repo, CancellationToken ct ) =>
            {
                await _repo.AddJenisBarang(dto);
                return Results.Created();
            });
        }
    }
}
