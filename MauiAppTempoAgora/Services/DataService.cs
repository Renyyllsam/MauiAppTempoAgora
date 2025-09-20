using MauiAppTempoAgora.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Threading.Tasks;

using Newtonsoft.Json.Linq; // Adicione esta linha
using MauiAppTempoAgora.Models;
using System.Net.Http;
using System.Threading.Tasks;

namespace MauiAppTempoAgora.Services
{
    public class DataService
    {
        public static async Task<Tempo?> GetPrevisao(string cidade)
        {
            Tempo? t = null;
            string chave = "6135072afe7f6cec1537d5cb08a5a1a2"; // Substitua pela sua chave da API
            string url = $"https://api.openweathermap.org/data/2.5/weather?q={cidade}&units=metric&appid={chave}";

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage resp = await client.GetAsync(url);

                if (resp.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    throw new Exception("Cidade não encontrada.");
                }

                if (resp.IsSuccessStatusCode)
                {
                    string json = await resp.Content.ReadAsStringAsync();
                    var rascunho = JObject.Parse(json);

                    t = new Tempo
                    {
                        lat = (double?)rascunho["coord"]["lat"],
                        lon = (double?)rascunho["coord"]["lon"],
                        description = (string?)rascunho["weather"][0]["description"],
                        main = (string?)rascunho["weather"][0]["main"],
                        temp_min = (double?)rascunho["main"]["temp_min"],
                        temp_max = (double?)rascunho["main"]["temp_max"],
                        speed = (double?)rascunho["wind"]["speed"],
                        visibility = (int?)rascunho["visibility"],
                        sunrise = (long?)rascunho["sys"]["sunrise"], // Mapeia diretamente para long
                        sunset = (long?)rascunho["sys"]["sunset"],   // Mapeia diretamente para long
                    };
                }
            }
            return t;
        }
    }
}