namespace Typpe;

public partial class App
{
    public App()
    {
        InitializeComponent();// Carrega os recursos globais (como dicionários de cores)
        Application.Current.UserAppTheme = AppTheme.Dark; // Força a rodar sempre no Dark Theme
    }
    
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new MainPage());
    }
}