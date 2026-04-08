using System.Collections.ObjectModel;

namespace Task1.View;

public class FileItem
{
    public string Name { get; set; }
    public string Path { get; set; }
    public string Icon { get; set; }
    public string Type { get; set; }
}

public partial class FileManagerPage : ContentPage
{
    private ObservableCollection<FileItem> _files;
    private List<FileItem> _allFiles;

    public FileManagerPage()
    {
        InitializeComponent();
        _files = new ObservableCollection<FileItem>();
        FilesCollectionView.ItemsSource = _files;
        LoadFiles();
    }

    private void LoadFiles()
    {
        _allFiles = new List<FileItem>();
        _files.Clear();

        var files = Directory.GetFiles(FileSystem.AppDataDirectory);

        foreach (var file in files)
        {
            var extension = Path.GetExtension(file).ToLower();
            var icon = GetFileIcon(extension);
            var type = GetFileType(extension);

            var fileItem = new FileItem
            {
                Name = Path.GetFileName(file),
                Path = file,
                Icon = icon,
                Type = type
            };

            _allFiles.Add(fileItem);
            _files.Add(fileItem);
        }
    }

    private string GetFileIcon(string extension)
    {
        return extension switch
        {
            ".jpg" or ".jpeg" or ".png" or ".gif" => "🖼️",
            ".pdf" => "📕",
            ".doc" or ".docx" => "📘",
            ".xls" or ".xlsx" => "📊",
            ".txt" => "📄",
            _ => "📎"
        };
    }

    private string GetFileType(string extension)
    {
        return extension switch
        {
            ".jpg" or ".jpeg" or ".png" or ".gif" => "image",
            ".pdf" or ".doc" or ".docx" or ".txt" => "document",
            _ => "other"
        };
    }

    private async void OnUploadFileClicked(object sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Выберите файл"
            });

            if (result != null)
            {
                var fileName = $"{DateTime.Now.Ticks}_{result.FileName}";
                var localPath = Path.Combine(FileSystem.AppDataDirectory, fileName);

                using (var sourceStream = await result.OpenReadAsync())
                using (var destStream = File.Create(localPath))
                {
                    await sourceStream.CopyToAsync(destStream);
                }

                LoadFiles();
                await DisplayAlert("Успешно", "Файл загружен!", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }

    private void OnFilterImagesClicked(object sender, EventArgs e)
    {
        var filtered = _allFiles.Where(f => f.Type == "image").ToList();
        _files.Clear();
        foreach (var file in filtered)
            _files.Add(file);
    }

    private void OnFilterDocumentsClicked(object sender, EventArgs e)
    {
        var filtered = _allFiles.Where(f => f.Type == "document").ToList();
        _files.Clear();
        foreach (var file in filtered)
            _files.Add(file);
    }

    private void OnClearFilterClicked(object sender, EventArgs e)
    {
        _files.Clear();
        foreach (var file in _allFiles)
            _files.Add(file);
    }
}