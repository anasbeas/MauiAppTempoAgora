using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;

namespace MauiAppTempoAgora;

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
            if (!string.IsNullOrEmpty(txt_cidade.Text))
            {
                if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                {
                    await DisplayAlert("Sem conexão", "Verifique sua conexão com a internet.", "OK");
                    return;
                }

                Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);

                if (t != null)
                {
                    string dados_previsao = $"Latitude: {t.lat} \n" +
                                            $"Longitude: {t.lon} \n" +
                                            $"Nascer do Sol: {t.sunrise} \n" +
                                            $"Pôr do Sol: {t.sunset} \n" +
                                            $"Temp Máx: {t.temp_max} \n" +
                                            $"Temp Min: {t.temp_min} \n" +
                                            $"Descrição: {t.description} \n" +
                                            $"Velocidade do Vento: {t.speed} \n" +
                                            $"Visibilidade: {t.visibility}";

                    lbl_res.Text = dados_previsao;
                }
                else
                {
                    lbl_res.Text = "Cidade não encontrada.";
                }
            }
            else
            {
                lbl_res.Text = "Preencha o nome da cidade.";
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", $"Ocorreu um erro: {ex.Message}", "OK");
        }
    }
}