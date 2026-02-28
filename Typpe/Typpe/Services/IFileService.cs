using Typpe.Models;

namespace Typpe.Services;

public interface IFileService
{
    Task<IEnumerable<FileItem>> GetTopFilesAsync(string folderPath, FileSortOrder sortOrder, int limit = 5);
}