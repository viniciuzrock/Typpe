using Typpe.Helpers;
using Typpe.Models;

namespace Typpe.Services;

public sealed class LocalFileService : IFileService
{
    public async Task<IEnumerable<FileItem>> GetTopFilesAsync(string folderPath, FileSortOrder sortOrder, int limit = 5)
    {
        //executa fora da thread de UI, para não travar
        return await Task.Run(() =>
        {
            var directory = new DirectoryInfo(folderPath);

            if (!directory.Exists) return Enumerable.Empty<FileItem>();

            try
            {
                var fileSystemInfos = directory.EnumerateFileSystemInfos();

                fileSystemInfos = sortOrder switch
                {
                    FileSortOrder.Newest => fileSystemInfos.OrderByDescending(x => x.LastWriteTimeUtc),
                    FileSortOrder.Oldest => fileSystemInfos.OrderBy(x => x.LastWriteTimeUtc),
                    FileSortOrder.Alphabetical => fileSystemInfos.OrderBy(x => x.Name),
                    _ => fileSystemInfos.OrderByDescending(x => x.LastWriteTimeUtc),
                };

                var results = new List<FileItem>();
                int shortCutIndex = 1; //atalho começa no 1
                //pegamos apenas 5 para nãog gerar icones de arquivos atoa
                foreach (var info in fileSystemInfos.Take(limit))
                {
                    bool isFolder = info.Attributes.HasFlag(FileAttributes.Directory);
                    //aplicar icones de PDF, excel e imagem e etc
                    string icon = isFolder ? FluentIcons.Folder : FluentIcons.File;

                    results.Add(new FileItem(
                        Name: info.Name,
                        FullPath: info.FullName,
                        Icon: icon,
                        Shortcut: shortCutIndex.ToString(),
                        IsFolder: isFolder
                    ));
                    shortCutIndex++;
                }

                return results;
            }
            catch (UnauthorizedAccessException e)
            {
                Console.WriteLine(e);
                return Enumerable.Empty<FileItem>();
            }
        });
    }
}