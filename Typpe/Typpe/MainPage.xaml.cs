namespace Typpe;
public partial class MainPage : ContentPage
{
    private enum AppState { Home, Arquivos }
    private AppState _currentState = AppState.Home;
    public MainPage() 
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        SearchInput.Focus();
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        
#if WINDOWS
        //Pega todos os textbox do windows que está por trás do entry 
        if (SearchInput.Handler?.PlatformView is not Microsoft.UI.Xaml.Controls.TextBox nativeTextBox) return;
        // Arranca a linha de foco azul e a borda inferior do Windows!
        nativeTextBox.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
        nativeTextBox.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
        // Remove a linha de foco inferior azul padrão do Windows
        nativeTextBox.Style = null;
        //Escuta cada tecla apertada
        nativeTextBox.KeyDown += (sender, args) =>
        {
            switch (args.Key)
            {
                // ESC fecha o aplicativo
                case Windows.System.VirtualKey.Escape:
                    Application.Current?.Quit();
                    break;
                // TAB volta para a Home (Se estivermos no modo Arquivos)
                case Windows.System.VirtualKey.Tab when _currentState == AppState.Arquivos:
                    // Dizemos ao Windows que nós mesmos lidamos com o TAB, pra ele não pular de campo
                    args.Handled = true; 
                    
                    // Voltamos para a tela inicial
                    ChangeStateTo(AppState.Home);
                    break;
            }
        };
#endif
    }
    
    // Toda vez que o texto muda, ele roda isso.
    private void OnInputTextChanged(object sender, TextChangedEventArgs e)
    {
        string text = e.NewTextValue;

        // SE estamos na Home e o usuário digitou "A" (ou "a")
        if (_currentState == AppState.Home && text.Equals("A", StringComparison.OrdinalIgnoreCase))
        {
            // 1. Apaga a letra "A" que o usuário acabou de digitar
            SearchInput.Text = ""; 
            
            // 2. Muda para o Estado de Arquivos
            ChangeStateTo(AppState.Arquivos);
        }
    }
    
    // Método responsável por orquestrar o design de acordo com o estado
    private void ChangeStateTo(AppState newState)
    {
        _currentState = newState;

        if (newState == AppState.Arquivos)
        {
            // 2. Transforma a Tag do lado direito para parecer um "Badge" ativo
            ContextTagLabel.Text = "Arquivos";
            ContextTagLabel.TextColor = Color.FromArgb("#30ABE8"); // O texto brilha no Azul Neon
            ContextTagBorder.Stroke = Color.Parse("#3330ABE8"); 
            
            // #1A é ~10% de opacidade (simulando bg-accent/10)
            ContextTagBorder.BackgroundColor = Color.Parse("#1A30ABE8");
            HomeLegendsGroup.IsVisible = false;
            FilesLegendsGroup.IsVisible = true;
            FilesCardsContainer.IsVisible = true;
            ResizeDynamicWindow(280);
        }
        else if (newState == AppState.Home)
        {
            // Reseta para a Home
            SearchInput.Placeholder = "Digite um comando...";
            
            // 2. Reseta a Tag da direita para o modo "Inativo"
            ContextTagLabel.IsVisible = false;
            HomeLegendsGroup.IsVisible = true;
            FilesLegendsGroup.IsVisible = false;
            FilesCardsContainer.IsVisible = false;
            ResizeDynamicWindow(115);
        }
    }
    
    // Método que conversa direto com o Windows para redimensionar a janela na hora
    private void ResizeDynamicWindow(int newHeight)
    {
#if WINDOWS
        if (this.Window?.Handler?.PlatformView is Microsoft.UI.Xaml.Window nativeWindow)
        {
            IntPtr windowHandle = WinRT.Interop.WindowNative.GetWindowHandle(nativeWindow);
            Microsoft.UI.WindowId windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(windowHandle);
            Microsoft.UI.Windowing.AppWindow appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);
            
            // Mantém a largura em 650 e injeta a nova altura
            appWindow.Resize(new Windows.Graphics.SizeInt32(650, newHeight));
        }
#endif
    }
}