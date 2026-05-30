using MauiAppHotel.Models;

namespace MauiAppHotel.Views;

public partial class ConfirmacaoPage : ContentPage
{
    public ConfirmacaoPage(Reserva reserva)
    {
        InitializeComponent();

        // O BindingContext recebe a reserva enviada pela tela anterior.
        // Todos os {Binding} do XAML passam a refletir os dados deste objeto.
        BindingContext = reserva;
    }

    private async void OnNovaReservaClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
