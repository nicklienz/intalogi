using System;

namespace intalogi.Features.GetJenisBarang
{
    public record GetJenisBarangResponse (Guid JenisBarangId, string Nama, Guid BarangId, string Name);
}
