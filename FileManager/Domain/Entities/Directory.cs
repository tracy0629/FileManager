
namespace FileManager.Domain.Entities
{
    public class Directory: FileSystemNode
    {
        private readonly List<FileSystemNode> _children = new();

        // 新增排序屬性：File = 檔案先, Folder = 資料夾先
        public string SortType { get; set; } = "Folder";
        
        public Directory(string name) : base(name) { }

        public void Add(FileSystemNode node)
        {
            _children.Add(node);
        }

        /// <summary> 組成目錄 </summary>
        /// <param name="indent"></param>
        public override void Display(int indent = 0)
        {
            int totalSize = FolderTotalSize();
            Console.WriteLine($"{new string(' ', indent)}．{Name} (總容量: {totalSize})");

            if (SortType == "File")
            {
                // 先檔案，再資料夾
                foreach (var file in _children.OfType<FileItem>())
                    file.Display(indent + 4);

                foreach (var dir in _children.OfType<Directory>())
                {
                    dir.Display(indent + 4);
                }
            }
            else
            {
                // 預設：先資料夾，再檔案
                foreach (var dir in _children.OfType<Directory>())
                    dir.Display(indent + 4);

                foreach (var file in _children.OfType<FileItem>())
                    file.Display(indent + 4);
            }
        }

        /// <summary>取得資料夾總容量 </summary>
        /// <returns></returns>
        public override int FolderTotalSize()
        {
            int total = 0;

            foreach(var child in _children)
            {
                total += child.FolderTotalSize();
            }
            return total;
        }

        public override List<FileItem> SearchByExtension(string extension)
        {
            var result = new List<FileItem>();

            foreach (var child in _children)
            {
                result.AddRange(child.SearchByExtension(extension));
            }

            return result;
        }
    }
}
