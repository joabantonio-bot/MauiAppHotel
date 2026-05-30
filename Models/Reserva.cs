namespace MauiAppHotel.Models;

/// <summary>
/// Modelo que representa uma reserva de hospedagem.
/// É usado como BindingContext para transportar os dados
/// da tela de Reserva para a tela de Confirmação.
/// </summary>
public class Reserva
{
    public string NomeHospede { get; set; } = string.Empty;

    public string TipoQuarto { get; set; } = string.Empty;

    public int QuantidadeHospedes { get; set; }

    public DateTime DataEntrada { get; set; }

    public DateTime DataSaida { get; set; }

    public bool CafeDaManha { get; set; }

    public decimal DiariaBase { get; set; }

    // Quantidade de diárias (mínimo de 1)
    public int Diarias
    {
        get
        {
            var dias = (DataSaida.Date - DataEntrada.Date).Days;
            return dias > 0 ? dias : 1;
        }
    }

    // Valor total: diária x quantidade de diárias (+ café da manhã por hóspede/dia)
    public decimal ValorTotal
    {
        get
        {
            var adicionalCafe = CafeDaManha ? 35m * QuantidadeHospedes * Diarias : 0m;
            return (DiariaBase * Diarias) + adicionalCafe;
        }
    }

    public string Resumo =>
        $"{TipoQuarto} • {QuantidadeHospedes} hóspede(s) • {Diarias} diária(s)";
}
