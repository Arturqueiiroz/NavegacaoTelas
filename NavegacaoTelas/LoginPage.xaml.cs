namespace NavegacaoTelas;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnEntrarClicked(object sender, EventArgs e)
    {
        // Simples: apenas valida campos preenchidos
        if (string.IsNullOrWhiteSpace(EmailEntry.Text) || string.IsNullOrWhiteSpace(SenhaEntry.Text))
        {
            await DisplayAlert("Ops", "Preencha email e senha.", "OK");
            return;
        }

        await DisplayAlert("Sucesso", "Login realizado (simulado).", "OK");
        await Shell.Current.GoToAsync(".."); // volta para a MainPage
    }

    private async void OnVoltarClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
