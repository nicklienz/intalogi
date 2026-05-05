using intalogi.Data;
using intalogi.Features.AddBarang;
using intalogi.Features.AddJenisBarang;
using intalogi.Features.AddOrder;
using intalogi.Features.AddPelanggan;
using intalogi.Features.GetBarangsByAvgHarga;
using intalogi.Features.GetBarangsByJenisBarang;
using intalogi.Features.GetJenisBarang;
using intalogi.Features.GetOrdersByBarang;
using intalogi.Features.GetOrdersByDate;
using intalogi.Features.GetOrdersByJenisBarang;
using intalogi.Features.GetOrdersByNilaiPenjualan;
using intalogi.Features.SoalLogika;
using intalogi.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(opt =>
{
   opt.UseSqlite("Data Source=intalogi.db");
});

builder.Services.AddScoped<IRepository, IntalogiRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

AddOrderEndpoint.MapEndpoint(app);
AddPelangganEndpoint.MapEndpoint(app);
AddJenisBarangEndpoint.MapEndpoint(app);
AddBarangEndpoint.MapEndpoint(app);

GetBarangsByAvgHargaEndpoint.MapEndpoint(app);
GetOrdersByDateEndpoint.MapEndpoint(app);
GetOrdersByBarangEndpoint.MapEndpoint(app);
GetOrdersByJenisBarangEndpoint.MapEndpoint(app);
GetBarangsByJenisBarangEndpoint.MapEndpoint(app);
GetOrdersByNilaiPenjualanEndpoint.MapEndpoint(app);
GetJenisBarangEndpoint.MapEndpoint(app);
SoalLogikaEndpoint.MapEndpoint(app);

app.UseHttpsRedirection();

app.Run();

