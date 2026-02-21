
namespace FileManager.Domain.Entities
{
    public abstract class FileSystemNode
    {
        public string Name { get; protected set; }

        protected FileSystemNode(string name)
        {
            Name = name;
        }

        public abstract void Display(int indent = 0);
        public abstract int FolderTotalSize();
        public abstract List<FileItem> SearchByExtension(string extension);
    }
}
