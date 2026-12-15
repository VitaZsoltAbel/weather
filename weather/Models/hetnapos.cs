using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http;
using System.Net.Http.Json;

namespace weather.Models
{
    public class hetnapos
    {
        public Hourly hourly { get; set; }

        public hetnapos(Hourly hourly)
        {
            this.hourly = hourly;
        }
    }

    public class Hourly
    {
        public List<String> time { get; set; }
        public List<int> temperature_2m { get; set; }
    }
}