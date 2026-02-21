
using FileManager.Domain.Interfaces;

namespace FileManager.Domain.Entities
{
    public class WordFile : FileItem
    {
        /// <summary> 頁數 </summary>
        public int Pages { get; }

        public WordFile(string name, int sizeKB, int pages): base(name, sizeKB)
        {
            Pages = pages;
        }

        public override void Display(int indent = 0)
        {
            Console.WriteLine($"{new string(' ', indent)}．{FileName} - [Word 檔案](頁數: {Pages}, 大小: {SizeKB}KB)");
        }
    }
}
