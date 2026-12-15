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
            public static async hetnapos GetHetnapos(String url)
            {
                var data = await client.GetFromJsonAsync<hetnapos>(url);
                return data;
            }
        }
    }

