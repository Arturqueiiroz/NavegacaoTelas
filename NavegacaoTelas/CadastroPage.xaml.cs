namespace NavegacaoTelas;

public partial class CadastroPage : ContentPage
{
    public CadastroPage()
    {
        InitializeComponent();
    }

    private async void OnCadastrarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NomeEntry.Text) ||
            string.IsNullOrWhiteSpace(EmailEntry.Text) ||
            string.IsNullOrWhiteSpace(SenhaEntry.Text))
        {
            await DisplayAlert("Ops", "Preencha todos os campos.", "OK");
            return;
        }

        // Exemplo: passar o nome para a tela de sucesso via querystring
        var nome = Uri.EscapeDataString(NomeEntry.Text);
        await Shell.Current.GoToAsync($"sucesso?nome={nome}");
    }

    private async void OnCancelarClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
