using FileManager.Domain.Entities;
using FileManager.Domain.Interfaces;

namespace FileManager.Infrastructure.Repositories
{
    public class InMemoryFileRepository: IFileRepository
    {
        private readonly List<FileItem> _files = new();

        public void Add(FileItem file)
        {
            _files.Add(file);
        }

        public IEnumerable<FileItem> GetAll()
        {
            return _files;
        }
    }
}
