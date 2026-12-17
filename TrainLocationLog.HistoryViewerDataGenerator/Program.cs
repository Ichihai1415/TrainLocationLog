namespace TrainLocationLog.HistoryViewerDataGenerator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("TrainLocationLog.HistoryViewerDataGenerator v1.0.0");
            if (args.Contains("-g"))
                Console.WriteLine("auto git push is enabled.");
            if (args.Contains("-c"))
                Console.WriteLine("auto close is enabled.");

            Console.WriteLine();
            if (File.Exists("TrainLocationLog.exe"))
            {

                if (File.Exists("output-dir.txt"))
                {
                    string outputDir = File.ReadAllText("output-dir.txt");
                    if (Directory.Exists(outputDir))
                    {
                        Console.WriteLine($"出力ディレクトリ: {outputDir}");


                        foreach (var comp in new string[] { "HF", "IR", "AK" })
                        {

                        }


                    }
                    else
                    {
                        Console.WriteLine($"出力ディレクトリが存在しません: {outputDir}");
                    }
                }
                else
                {
                    Console.WriteLine("出力ディレクトリを指定してください（output-dir.txt）。");
                    File.WriteAllText("output-dir.txt", "");
                }
            }
            else
            {
                Console.WriteLine("TrainLocationLog.exeと同じディレクトリに配置してください。");
            }

            if (!args.Contains("-c"))
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("何かキーを押すと終了します。");
                Console.ReadKey();
            }
        }
    }

    //dateTime,company,type,from,to,delay,other
    public class Data
    {
        public required string CreatedAt { get; set; }

        public required string TrainNum { get; set; }

        public required List<C_Date> DateData { get; set; }

        public class C_Date
        {
            public required string Date { get; set; }

            public required List<C_Single> SingleDatas { get; set; }
            public class C_Single
            {
                public required string DateTime { get; set; }
                public required string DataCompany { get; set; }
                public required string Type { get; set; }
                public required string From { get; set; }
                public required string To { get; set; }
                public required string Delay { get; set; }
                public required string Other { get; set; }
            }
        }

    }
}
