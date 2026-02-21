
using FileManager.Domain.Interfaces;

namespace FileManager.Domain.Entities
{
    public class ImageFile : FileItem
    {
        /// <summary> 寬度 </summary>
        public int Width { get; }

        /// <summary> 高度 </summary>
        public int Hight { get; }

        public ImageFile(string name, int sizeKB, int width, int hight) : base(name, sizeKB)
        {
            Width = width;
            Hight = hight;
        }

        public override void Display(int indent = 0)
        {
            Console.WriteLine($"{new string(' ', indent)}．{FileName} - [圖片](解析度: {Width}*{Hight}, 大小: {SizeKB}KB)");
        }
    }
}
