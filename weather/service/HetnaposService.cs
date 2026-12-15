using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using weather.Models;

namespace weather.service
{
    public static class HetnaposService
    {
        public static HttpClient client = new HttpClient();

        public static async Task<hetnapos> GetHetnapos(string url)
        {
            var data = await client.GetFromJsonAsync<hetnapos>(url);

            if (data == null)
            {
                throw new Exception("Nem sikerült lekérni az időjárási adatokat!");
            }

            return data;
        }
    }
}
