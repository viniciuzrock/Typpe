
using System.Runtime.InteropServices; // 8. Adicionamos isso para importar funções profundas do Windows
using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;
using Typpe.Services; // Permite interceptar eventos de criação da janela do sistema operacional

// Se o compilador estiver gerando o aplicativo para o Windows, ele importa as bibliotecas nativas da Microsoft
#if WINDOWS
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Windows.Graphics;
using Microsoft.UI.Xaml.Media;
#endif

namespace Typpe;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                fonts.AddFont("SegoeIcons.ttf", "SegoeFluentIcons");
            })
            .ConfigureLifecycleEvents(events =>
            {
#if WINDOWS
                events.AddWindows(windowsLifecycleBuilder =>
                {
                    windowsLifecycleBuilder.OnWindowCreated(window =>
                    {
                        WindowsUiHelper.ApplyPremiumTyppeStyle(window);
                    });
                });
#endif
            })
            .Services
                .AddSingleton<IFileService, LocalFileService>()
                .AddTransient<ViewModels.MainViewModel>()//validar o trasiente
                .AddTransient<MainPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
    
    
    #if WINDOWS
    private static class WindowsUiHelper
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        // ✅ NOVO: P/Invoke para transparência real
        [DllImport("user32.dll")]
        private static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte bAlpha, uint dwFlags);


        // Constantes do Windows
        private const int GwlStyle = -16;
        private const int WsCaption = 0x00C00000;
        private const int WsThickframe = 0x00040000;
        private const int WsSysmenu = 0x00080000;
        private const int WsMinimizebox = 0x00020000;
        private const int WsMaximizebox = 0x00010000;
        
        // ✅ NOVO: Constantes para transparência
        private const int GwlExStyle = -20;
        private const int WsExLayered = 0x00080000;
        private const uint LwaColorkey = 0x00000001;

        private const int DwmwaUseImmersiveDarkMode = 20;
        private const int DwmwaWindowCornerPreference = 33; // Permite controlar os cantos
        private const int DwmwcpRound = 2; // Força cantos arredondados

        public static void ApplyPremiumTyppeStyle(Microsoft.UI.Xaml.Window mauiWindow)
        {
            IntPtr nativeWindowHandle = WinRT.Interop.WindowNative.GetWindowHandle(mauiWindow);
            WindowId win32WindowsId = Win32Interop.GetWindowIdFromWindow(nativeWindowHandle);
            AppWindow appWindow = AppWindow.GetFromWindowId(win32WindowsId);
            appWindow.TitleBar.BackgroundColor = null;
            
            mauiWindow.ExtendsContentIntoTitleBar = true;
            mauiWindow.SetTitleBar(null);
            
            // 2. Força o Modo Escuro Nativo
            int isDarkMode = 1;
            _ = DwmSetWindowAttribute(nativeWindowHandle, DwmwaUseImmersiveDarkMode, ref isDarkMode, sizeof(int));

            // 3. Devolve os cantos arredondados que perdemos
            int cornerPreference = DwmwcpRound;
            _ = DwmSetWindowAttribute(nativeWindowHandle, DwmwaWindowCornerPreference, ref cornerPreference, sizeof(int));

            // 4. Remove a borda física/resize (Seu código original limpo)
            int style = GetWindowLong(nativeWindowHandle, GwlStyle);
            style &= ~WsCaption;
            style &= ~WsThickframe;
            style &= ~WsSysmenu;
            style &= ~WsMinimizebox;
            style &= ~WsMaximizebox;
            SetWindowLong(nativeWindowHandle, GwlStyle, style);

            // ✅ NOVO: Ativa transparência real — pixels pretos (#000000) viram transparentes
            int exStyle = GetWindowLong(nativeWindowHandle, GwlExStyle);
            exStyle |= WsExLayered;
            SetWindowLong(nativeWindowHandle, GwlExStyle, exStyle);
            SetLayeredWindowAttributes(nativeWindowHandle, 0x00000000, 255, LwaColorkey);

            
            // 5. Configura o Presenter para não ter bordas
            if (appWindow.Presenter is OverlappedPresenter presenter)
            {
                presenter.SetBorderAndTitleBar(false, false);
                presenter.IsResizable = false;
                presenter.IsMaximizable = false;
                presenter.IsMinimizable = false;
            }

            // 6. Centralização e Tamanho
            int windowWidth = 650;
            int windowHeight = 150;
            var displayArea = DisplayArea.GetFromWindowId(win32WindowsId, DisplayAreaFallback.Primary);
            int x = (displayArea.WorkArea.Width - windowWidth) / 2;
            int y = (displayArea.WorkArea.Height - windowHeight) / 3;

            appWindow.MoveAndResize(new RectInt32(x, y, windowWidth, windowHeight));
        }
    }
    #endif
}