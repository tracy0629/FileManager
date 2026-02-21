
using FileManager.Domain.Entities;

class Program
{
    static void Main(string[] args)
    {
        var root = GetFloder();

        // 輸出整個目錄
        root.Display();

        SearchByExtension(root);
    }

    /// <summary> 取得目錄 </summary>
    static FileManager.Domain.Entities.Directory GetFloder()
    {
        Console.WriteLine("\n ----- 輸出整個目錄 -----\n");
        var root = new FileManager.Domain.Entities.Directory("根目錄(Root)");
        var documents = new FileManager.Domain.Entities.Directory("專案文件(Project_Docs)-[目錄]");
        var note = new FileManager.Domain.Entities.Directory("個人筆記(Personal_Notes)-[目錄]") { SortType = "File" };
        var backUp = new FileManager.Domain.Entities.Directory("2025備份(Archive_2025)-[子目錄]");

        // Root 下的檔案
        root.Add(new TextFile("README.txt", 500, "ASCII"));
        // 將 Documents 目錄加入 Root 目錄
        root.Add(documents);

        // Documents 下的檔案
        documents.Add(new WordFile("需求規格書.docx", 500, 15));
        documents.Add(new ImageFile("系統架構圖.png", 2, 1920, 1080));

        // Documents子目錄 Note 下的檔案
        note.Add(new TextFile("待辦清單.txt", 1, "UTF-8"));
        // 將 BackUp 目錄加入 Note 目錄
        note.Add(backUp);

        // BackUp 下的檔案
        backUp.Add(new WordFile("舊會議記錄.docx", 200, 5));

        root.Add(note);

        return root;
    }

    /// <summary> 查詢特定格式的檔案 </summary>
    static void SearchByExtension(FileManager.Domain.Entities.Directory root)
    {
        while(true)
        {
            Console.WriteLine("\n ----- 根據檔案類型進行查詢 -----\n");
            Console.WriteLine("請輸入要搜尋的副檔名，例如: docx, txt, png (若欲結束查詢請輸入 exit)：");
            string? findExtension = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(findExtension))
            {
                Console.WriteLine("搜尋結果：請輸入正確檔名");
                continue;
            }

            if (string.Equals(findExtension, "exit", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("\n查詢結束。");
                break;
            }

            if (!findExtension.StartsWith("."))
            {
                findExtension = "." + findExtension;
            }

            List<FileItem> results = root.SearchByExtension(findExtension);

            Console.WriteLine($"\n搜尋檔案格式-> {findExtension}：");

            if (results.Count == 0)
            {
                Console.WriteLine("找不到符合的檔案。");
            }
            else
            {
                foreach (var file in results)
                {
                    file.Display(4);
                }
            }
        }        
    }
}
