
namespace FileManager.Domain.Entities
{
    public abstract class FileItem: FileSystemNode
    {
        /// <summary> 檔案名稱 </summary>
        public string FileName { get; protected set; }

        /// <summary> 檔案大小(KB) </summary>
        public int SizeKB { get; protected set; }

        /// <summary> 建立日期 </summary>
        public DateTime CreatedDate { get; protected set; }

        protected FileItem(string name, int sizeKB): base(name)
        {
            FileName = name;
            SizeKB = sizeKB;
            CreatedDate = DateTime.Now;
        }

        public override int FolderTotalSize()
        {
            return SizeKB;
        }

        public override List<FileItem> SearchByExtension(string extension)
        {
            var result = new List<FileItem>();

            if (Name.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
            {
                result.Add(this);
            }

            return result;
        }
    }
}
