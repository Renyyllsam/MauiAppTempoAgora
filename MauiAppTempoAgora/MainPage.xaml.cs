using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;

namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(txt_cidade.Text))
                {
                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);

                    if (t != null)
                    {
                        // Aqui o erro é corrigido:
                        // As propriedades sunrise e sunset agora são do tipo long.
                        var sunriseTime = DateTimeOffset.FromUnixTimeSeconds(t.sunrise ?? 0).ToLocalTime();
                        var sunsetTime = DateTimeOffset.FromUnixTimeSeconds(t.sunset ?? 0).ToLocalTime();

                        string dados_previsao =
                            $"Descrição: {t.description}\n" +
                            $"Vento: {t.speed} m/s\n" +
                            $"Visibilidade: {t.visibility}\n" +
                            $"Nascer do Sol: {sunriseTime:HH:mm}\n" +
                            $"Pôr do Sol: {sunsetTime:HH:mm}\n" +
                            $"Temp Máx: {t.temp_max}°C\n" +
                            $"Temp Min: {t.temp_min}°C\n" +
                            $"Latitude: {t.lat}\n" +
                            $"Longitude: {t.lon}";

                        lbl_res.Text = dados_previsao;
                    }
                    else
                    {
                        lbl_res.Text = "Sem dados de previsão para a cidade informada.";
                    }
                }
                else
                {
                    lbl_res.Text = "Por favor, digite o nome de uma cidade.";
                }
            }
            catch (System.Net.Http.HttpRequestException)
            {
                await DisplayAlert("Erro de Conexão", "Verifique sua conexão com a internet.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", $"Ocorreu um erro: {ex.Message}", "OK");
            }
        }
    }
}