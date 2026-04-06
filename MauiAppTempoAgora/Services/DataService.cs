using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using MauiAppTempoAgora.Models;
using Newtonsoft.Json.Linq;

namespace MauiAppTempoAgora.Services
{
    public class DataService
    {
        public static async Task<Tempo?> GetPrevisao(string cidade0)
        {
            Tempo? t = null;


            string chave = "b8cd92520a71f7fc758cce29cd2e4015";
            
            string url = $"https://api.openweathermap.org/data/2.5/weather?" +
                         $"q={cidade0}&appid={chave}&units=metric&lang=pt_br";

            using (HttpClient client = new HttpClient())
            {

                try
                {
                    HttpResponseMessage resp = await client.GetAsync(url);

                    
                    if (resp.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        throw new Exception("Cidade não encontrada.");
                    }

                    
                    if (!resp.IsSuccessStatusCode)
                    {
                        throw new Exception("Erro ao buscar dados da API.");
                    }

                    string json = await resp.Content.ReadAsStringAsync();

                    var rascunho = JObject.Parse(json);

                    DateTime time = new();
                    DateTime sunrise = time.AddSeconds((double)rascunho["sys"]["sunrise"]).ToLocalTime();
                    DateTime sunset = time.AddSeconds((double)rascunho["sys"]["sunset"]).ToLocalTime();

                    t = new()
                    {
                        lon = (double)rascunho["coord"]["lon"],
                        lat = (double)rascunho["coord"]["lat"],
                        temp_min = (double)rascunho["main"]["temp_min"],
                        temp_max = (double)rascunho["main"]["temp_max"],
                        sunrise = sunrise.ToString(),
                        sunset = sunset.ToString(),
                        main = (string)rascunho["weather"][0]["main"],
                        description = (string)rascunho["weather"][0]["description"],
                        speed = (double)rascunho["wind"]["speed"],
                        visibility = (int)rascunho["visibility"],
                    };
                }
                catch (HttpRequestException)
                {
                    throw new Exception("Sem conexão com a internet.");
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }//Fecha laço using



                return t;
        }
}
    }
