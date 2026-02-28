using System.Collections.ObjectModel;
using System.Diagnostics;
using Typpe.Models;
using Typpe.Services;

namespace Typpe.ViewModels;

public enum AppState 
{ 
    Home,              // Nível 0: Input vazio
    DirectorySelection, // Nível 1: Escolhendo a pasta (Mostra cards D, E, I)
    FileList            // Nível 2: Dentro da pasta (Mostra o Top 5)
}

public class MainViewModel : BaseViewModel
{
    private readonly IFileService _fileService;
    private string? _currentFolderPath;
    
    // --- PROPRIEDADES QUE O XAML VAI OBSERVAR ---

    private AppState _currentState = AppState.Home;
    public AppState CurrentState 
    { 
        get => _currentState; 
        private set => SetProperty(ref _currentState, value); 
    }

    private string _contextTagText = "TYPPE";
    public string ContextTagText 
    { 
        get => _contextTagText; 
        set => SetProperty(ref _contextTagText, value); 
    }

    private bool _isContextTagVisible;
    public bool IsContextTagVisible 
    { 
        get => _isContextTagVisible; 
        set => SetProperty(ref _isContextTagVisible, value); 
    }
    
    private FileSortOrder _currentSortOrder = FileSortOrder.Newest;

    // A Lista "Viva" que o XAML vai desenhar na tela automaticamente
    public ObservableCollection<FileItem> TopFiles { get; } = [];

    // Injeção de Dependência (SOLID)
    public MainViewModel(IFileService fileService)
    {
        _fileService = fileService;
        ChangeState(AppState.Home);
    }

    // --- MÁQUINA DE ESTADOS ---

    public void ChangeState(AppState newState, string? folderPath = null, string? folderName = null)
    {
        CurrentState = newState;

        switch (newState)
        {
            case AppState.Home:
                IsContextTagVisible = false;
                TopFiles.Clear();
                _currentFolderPath = null;
                break;
            case AppState.DirectorySelection:
                ContextTagText = "Arquivos";
                IsContextTagVisible = true;
                TopFiles.Clear();
                _currentFolderPath = null;
                break;
            case AppState.FileList:
                ContextTagText = folderName ?? "Pasta";
                IsContextTagVisible = true;
                _currentFolderPath = folderPath;
                _currentSortOrder = FileSortOrder.Newest; // Padrão ao entrar na pasta
            
                // Dispara a busca asíncrona no disco físico
                _ = LoadFilesAsync();
                break;
        }
    }
    
    private async Task LoadFilesAsync()
    {
        if (string.IsNullOrEmpty(_currentFolderPath)) return;

        // Vai até o Windows buscar os arquivos usando o serviço da Etapa 1
        var files = await _fileService.GetTopFilesAsync(_currentFolderPath, _currentSortOrder, 5);

        // Atualiza a tela na Thread principal (UI Thread)
        MainThread.BeginInvokeOnMainThread(() =>
        {
            TopFiles.Clear();
            foreach (var file in files)
            {
                TopFiles.Add(file);
            }
        });
    }
    
    public void ProcessFileListCommand(string key)
    {
        key = key.ToUpper();

        // Ordenação
        if (key == "N") { _currentSortOrder = FileSortOrder.Newest; _ = LoadFilesAsync(); return; }
        if (key == "O") { _currentSortOrder = FileSortOrder.Oldest; _ = LoadFilesAsync(); return; }
        if (key == "Z") { _currentSortOrder = FileSortOrder.Alphabetical; _ = LoadFilesAsync(); return; }

        // Abrir arquivo (Teclas 1 a 5)
        var selectedFile = TopFiles.FirstOrDefault(f => f.Shortcut == key);
        if (selectedFile != null)
        {
            OpenFile(selectedFile.FullPath);
        }
    }
    
    private void OpenFile(string path)
    {
        try
        {
            Process.Start(new ProcessStartInfo { FileName = path, UseShellExecute = true, Verb = "open" });
            // Volta para a Home silenciosamente após abrir o arquivo
            ChangeState(AppState.Home);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Erro ao abrir: {ex.Message}");
        }
    }
}