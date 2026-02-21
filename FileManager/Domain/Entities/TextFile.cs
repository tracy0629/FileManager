
namespace FileManager.Domain.Entities
{
    public class TextFile : FileItem
    {
        /// <summary> 編碼類型 </summary>
        public string EncodingType { get; }

        public TextFile(string name, int sizeKB, string encodingType) : base(name, sizeKB)
        {
            EncodingType = encodingType;
        }

        public override void Display(int indent = 0)
        {
            Console.WriteLine($"{new string(' ', indent)}．{FileName} - [純文字檔](編碼: {EncodingType}, 大小: {SizeKB}KB)");
        }
    }
}
