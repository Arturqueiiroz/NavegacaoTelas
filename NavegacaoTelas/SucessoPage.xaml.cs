namespace NavegacaoTelas;

[QueryProperty(nameof(Nome), "nome")]
public partial class SucessoPage : ContentPage
{
    private string _nome = string.Empty;

    public string Nome
    {
        get => _nome;
        set
        {
            _nome = Uri.UnescapeDataString(value ?? string.Empty);
            MensagemLabel.Text = $"Cadastro de {_nome} realizado com sucesso!";
        }
    }

    public SucessoPage()
    {
        InitializeComponent();
    }

    private async void OnVoltarInicioClicked(object sender, EventArgs e)
    {
        // Pop para a raiz da pilha (MainPage)
        await Shell.Current.GoToAsync("//MainPage"); // alternativa: Navigation.PopToRootAsync()
        // Dica: com Shell, usar rotas absolutas com // pode resetar a pilha
    }
}
