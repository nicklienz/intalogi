using System;
using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace intalogi.Features.SoalLogika
{
    public static class SoalLogikaEndpoint
    {   
        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/logika", async([FromQuery] string inputText) =>
            {
                string result = ConvertString(inputText);
                return Results.Ok(result);
            });
        }

        private static string ConvertString(string inputText)
        {
                //string input misal = "INFORMATIKA JOGJAKARTA"
                //output = "A5I2R2T2K2J2NFOMG"

                //hilangkan spasi
                string cleanSpasi = inputText.Replace(" ","");

                //hitung jumlah huruf per karakter
                Dictionary<char, int> hitungHuruf= new Dictionary<char, int>();
                foreach (char c in cleanSpasi)
                {
                    if (hitungHuruf.ContainsKey(c)) hitungHuruf[c]++;
                    else hitungHuruf[c] = 1;
                }
                //urutkan int terbanyak
                var sortedHitungHuruf = hitungHuruf.OrderByDescending(sh => sh.Value);

                //balikkan ke string
                StringBuilder sb = new StringBuilder();
                foreach(var s in sortedHitungHuruf)
                {
                    sb.Append(s.Key);
                    if(s.Value > 1) sb.Append(s.Value);
                }    
                return sb.ToString();            
        }
    }
}
