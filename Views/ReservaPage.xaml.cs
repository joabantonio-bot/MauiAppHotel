using MauiAppHotel.Models;

namespace MauiAppHotel.Views;

public partial class ReservaPage : ContentPage
{
    private decimal _diariaBase = 250m;

    public ReservaPage()
    {
        InitializeComponent();

        // Datas padrão: check-in hoje, check-out amanhã
        dpEntrada.Date = DateTime.Today;
        dpEntrada.MinimumDate = DateTime.Today;
        dpSaida.Date = DateTime.Today.AddDays(1);
        dpSaida.MinimumDate = DateTime.Today.AddDays(1);

        pickerQuarto.SelectedIndex = 0;
    }

    private void OnQtdHospedesChanged(object sender, ValueChangedEventArgs e)
    {
        lblQtdHospedes.Text = ((int)e.NewValue).ToString();
    }

    private void OnQuartoSelecionado(object sender, EventArgs e)
    {
        _diariaBase = pickerQuarto.SelectedIndex switch
        {
            0 => 250m,
            1 => 420m,
            2 => 680m,
            _ => 250m
        };
    }

    private async void OnConfirmarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNome.Text))
        {
            await DisplayAlert("Atenção", "Informe o nome do hóspede.", "OK");
            return;
        }

        if (pickerQuarto.SelectedIndex < 0)
        {
            await DisplayAlert("Atenção", "Selecione o tipo de quarto.", "OK");
            return;
        }

        if (dpSaida.Date <= dpEntrada.Date)
        {
            await DisplayAlert("Atenção", "O check-out deve ser depois do check-in.", "OK");
            return;
        }

        // Monta o objeto Reserva que será o BindingContext da próxima tela
        var reserva = new Reserva
        {
            NomeHospede = txtNome.Text.Trim(),
            TipoQuarto = pickerQuarto.SelectedItem?.ToString()?.Split('-')[0].Trim() ?? "Standard",
            QuantidadeHospedes = (int)stepperHospedes.Value,
            DataEntrada = dpEntrada.Date,
            DataSaida = dpSaida.Date,
            CafeDaManha = switchCafe.IsToggled,
            DiariaBase = _diariaBase
        };

        // Navega para a confirmação enviando a reserva via BindingContext
        await Navigation.PushAsync(new ConfirmacaoPage(reserva));
    }
}
