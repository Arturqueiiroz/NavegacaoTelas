namespace NavegacaoTelas;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Registros das rotas para navegação
        Routing.RegisterRoute("login", typeof(LoginPage));
        Routing.RegisterRoute("cadastro", typeof(CadastroPage));
        Routing.RegisterRoute("sucesso", typeof(SucessoPage));
    }
}
