
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using weather.Models;
using weather.service;

namespace weather
{
    public partial class MainWindow : Window
    {

        string hetnapos_url = "https://api.open-meteo.com/v1/forecast?latitude=48.1033&longitude=20.7781&hourly=temperature_2m,precipitation,precipitation_probability&daily=temperature_2m_min,temperature_2m_max,precipitation_sum,precipitation_probability_max&forecast_days=7&timezone=Europe%2FBudapest";


        hetnapos adatok;
        List<int> orak = new List<int>();

        public MainWindow()
        {
            InitializeComponent();
            LoadOpenMeteo();
        }

        private async void LoadOpenMeteo()
        {
            try
            {
                statusz.Text = "Adatok betöltése...";

                adatok = await HetnaposService.GetHetnapos(hetnapos_url);

                nap.Items.Clear();

                foreach (string datum in adatok.daily.time)
                {
                    DateTime napDatum = DateTime.Parse(datum);

                    nap.Items.Add(napDatum.ToString("yyyy. MM. dd."));
                }

                nap.SelectedIndex = 0;

                statusz.Text = "Adatok sikeresen betöltve!";
            }
            catch (Exception ex)
            {
                statusz.Text = "Hiba történt az adatok betöltésekor!";
                MessageBox.Show(ex.Message);
            }
        }

        private void nap_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (adatok == null || nap.SelectedIndex < 0)
                return;

            int index = nap.SelectedIndex;

            string datum = adatok.daily.time[index];

            DateTime napDatum = DateTime.Parse(datum);

            kivalasztottNap.Text = napDatum.ToString("yyyy. MMMM dd.");

            minimum.Text = adatok.daily.temperature_2m_min[index] + " °C";
            maximum.Text = adatok.daily.temperature_2m_max[index] + " °C";

            csapadek.Text = adatok.daily.precipitation_sum[index].ToString("0.0") + " mm";

            csapadekEsely.Text = adatok.daily.precipitation_probability_max[index] + " %";


            ora.Items.Clear();
            orak.Clear();

            for (int i = 0; i < adatok.hourly.time.Count; i++)
            {
                if (adatok.hourly.time[i].StartsWith(datum))
                {
                    DateTime idopont = DateTime.Parse(
                        adatok.hourly.time[i],
                        CultureInfo.InvariantCulture
                    );

                    ora.Items.Add(idopont.ToString("HH:mm"));
                    orak.Add(i);
                }
            }

            if (ora.Items.Count > 0)
                ora.SelectedIndex = 0;
        }

        private void ora_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (adatok == null || ora.SelectedIndex < 0)
                return;

            int index = orak[ora.SelectedIndex];

            double homerseklet = adatok.hourly.temperature_2m[index];

            fok.Content = homerseklet.ToString("0.0") + " °C";


            double mennyiseg = adatok.hourly.precipitation[index];
            double esely = adatok.hourly.precipitation_probability[index];

            orankentiCsapadek.Text = mennyiseg.ToString("0.0") + " mm";
            orankentiEsely.Text = esely + " %";

        }
    }
}
