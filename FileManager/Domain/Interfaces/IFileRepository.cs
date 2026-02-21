using FileManager.Domain.Entities;

namespace FileManager.Domain.Interfaces
{
    public interface IFileRepository
    {
        void Add(FileItem file);

        IEnumerable<FileItem> GetAll();
    }
}
