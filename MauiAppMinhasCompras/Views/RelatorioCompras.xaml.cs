using MauiAppMinhasCompras.Models;

namespace MauiAppMinhasCompras.Views;

public partial class RelatorioCompras : ContentPage
{
    public RelatorioCompras()
    {
        InitializeComponent();
        dp_inicio.Date = DateTime.Today.AddDays(-7);
        dp_fim.Date = DateTime.Today;
    }

    private async void Filtrar_Clicked(object sender, EventArgs e)
    {
        try
        {
            var inicio = dp_inicio.Date;
            var fim = dp_fim.Date;

            List<Produto> produtos = await App.Db.GetAll();

            var filtrados = produtos
                .Where(p => p.DataCadastro.Date >= inicio && p.DataCadastro.Date <= fim)
                .OrderBy(p => p.DataCadastro)
                .ToList();

            lst_relatorio.ItemsSource = filtrados;

            if (!filtrados.Any())
                await DisplayAlert("Aviso", "Nenhum produto encontrado nesse período.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }
}
