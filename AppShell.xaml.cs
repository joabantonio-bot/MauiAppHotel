using MauiAppHotel.Views;

namespace MauiAppHotel;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Rota para a tela de confirmação, navegada via BindingContext
        Routing.RegisterRoute(nameof(ConfirmacaoPage), typeof(ConfirmacaoPage));
    }
}
