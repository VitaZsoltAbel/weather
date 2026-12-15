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
        public Daily daily { get; set; }
    }

    public class Hourly
    {
        public List<string> time { get; set; }
        public List<double> temperature_2m { get; set; }
    }

    public class Daily
    {
        public List<string> time { get; set; }
        public List<double> temperature_2m_min { get; set; }
        public List<double> temperature_2m_max { get; set; }
    }
}
