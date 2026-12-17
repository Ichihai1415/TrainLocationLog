using System.Diagnostics;
using System.IO.Compression;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;

namespace TrainLocationLog.HistoryViewerDataGenerator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("TrainLocationLog.HistoryViewerDataGenerator v1.0.0\n");
            if (args.Contains("-g"))
                Console.WriteLine("Info: auto git push is enabled.");
            if (args.Contains("-c"))
                Console.WriteLine("Info: auto close is enabled.");

            Console.WriteLine();
            if (File.Exists("TrainLocationLog.exe"))
            {
                if (File.Exists("TrainLocationLog.HistoryViewerDataGenerator.output-dir.txt"))
                {
                    string outputDir = File.ReadAllText("TrainLocationLog.HistoryViewerDataGenerator.output-dir.txt");
                    if (Directory.Exists(outputDir))
                    {
                        var trainNumDatas = new List<Data.C_TrainNum>();

                        foreach (var comp in new string[] { "HF", "IR", "AK" })
                        {
                            var files = Directory.EnumerateFiles("log\\" + comp, "*", SearchOption.AllDirectories);
                            //"C:\Users\proje\source\repos\TrainLocationLog\TrainLocationLog\bin\x64\Debug\net10.0\log\AK\202612\01\420M.csv"

                            foreach (var file in files)
                            {
                                Console.WriteLine(file);
                                var fileParam = file.Split('\\');
                                var date = fileParam[^3].Insert(4, "/") + "/" + fileParam[^2];
                                var num = fileParam[^1].Replace(".csv", "");
                                var lines = File.ReadAllLines(file).Skip(1).Select(line => line.Split(',')).Where(x => x.Length > 0);
                                //dateTime,company,type,from,to,delay,other
                                var singleDatas = lines.Select(x => new Data.C_TrainNum.C_Date.C_Single
                                {
                                    DateTime = DateTime.Parse(x[0]),
                                    Company = x[1],
                                    Type = x[2],
                                    From = x[3],
                                    To = x[4],
                                    Delay = x[5],
                                    Other = x[6]
                                });

                                var trainNumData = trainNumDatas.Find(x => x.TrainNum == num);
                                if (trainNumData == null)
                                {
                                    trainNumData = new Data.C_TrainNum { CreatedAt = DateTime.Now.ToString(), TrainNum = num, DateDatas = [] };
                                    trainNumDatas.Add(trainNumData);
                                }

                                trainNumData.DateDatas.Add(new Data.C_TrainNum.C_Date
                                {
                                    Date = date,
                                    SingleDatas = [.. singleDatas]
                                });

                            }
                            GC.Collect();
                        }

                        var data = new Data
                        {
                            CreatedAt = DateTime.Now.ToString(),
                            TrainNumDatas = trainNumDatas
                        };

                        foreach (var trainNumData in data.TrainNumDatas)
                        {
                            trainNumData.DateDatas = [.. trainNumData.DateDatas.OrderBy(dateData => dateData.Date, StringComparer.Ordinal)];
                            foreach (var dateData in trainNumData.DateDatas)
                                dateData.SingleDatas = [.. dateData.SingleDatas.OrderBy(singleData => singleData.DateTime)];
                        }

                        //CompressAndWrite(outputDir + "\\" + "data.json.gz", JsonSerializer.Serialize(data));
                        var config = new JsonSerializerOptions { Encoder = JavaScriptEncoder.Create(UnicodeRanges.All) };
                        foreach (var trainNumData in trainNumDatas)
                        {
                            CompressAndWrite(outputDir + "\\" + trainNumData.TrainNum + ".json.gz", JsonSerializer.Serialize(trainNumData, config));
                            Console.WriteLine(outputDir + "\\" + trainNumData.TrainNum + ".json.gz");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Warn: 出力ディレクトリが存在しません: {outputDir}");
                    }
                }
                else
                {
                    Console.WriteLine("Warn: 出力ディレクトリを指定してください（TrainLocationLog.HistoryViewerDataGenerator.output-dir.txt）。");
                    File.WriteAllText("TrainLocationLog.HistoryViewerDataGenerator.output-dir.txt", "");
                }


                if (args.Contains("-g"))
                {
                    Console.WriteLine("\n[info] git start");

                    var dir = args[Array.IndexOf(args, "-g") + 1].Replace("\"", "");
                    if (dir == "" || !Directory.Exists(dir)) dir = File.ReadAllText("TrainLocationLog.HistoryViewerDataGenerator.output-dir.txt");
                    Console.WriteLine("\n[info] dir:" + dir);

                    var psi1 = new ProcessStartInfo
                    {
                        FileName = "git",
                        Arguments = "add .",
                        WorkingDirectory = dir,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true
                    };

                    var psi2 = new ProcessStartInfo
                    {
                        FileName = "git",
                        Arguments = "commit -m\"[add] TLL " + DateTime.Now.ToString("yyyy/MM/dd") + " (Executed by TrainLocationLog.HistoryViewerDataGenerator)\"",
                        WorkingDirectory = dir,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true
                    };

                    var psi3 = new ProcessStartInfo
                    {
                        FileName = "git",
                        Arguments = "push",
                        WorkingDirectory = dir,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true
                    };

                    Console.WriteLine("\ngit add .");
                    using var process1 = Process.Start(psi1)!;
                    process1.WaitForExit();
                    Console.WriteLine(process1.StandardOutput.ReadToEnd());

                    Console.WriteLine("\ngit " + "commit -m\"[add] TLL " + DateTime.Now.ToString("yyyy/MM/dd") + " (Executed by TrainLocationLog.HistoryViewerDataGenerator)\"");
                    using var process2 = Process.Start(psi2)!;
                    process2.WaitForExit();
                    Console.WriteLine(process2.StandardOutput.ReadToEnd());

                    Console.WriteLine("\ngit push");
                    using var process3 = Process.Start(psi3)!;
                    process3.WaitForExit();
                    Console.WriteLine(process3.StandardOutput.ReadToEnd());
                }
            }
            else
            {
                Console.WriteLine("Warn: TrainLocationLog.exeと同じディレクトリに配置してください。");
            }

            if (!args.Contains("-c"))
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("何かキーを押すと終了します。");
                Console.ReadKey();
            }
        }

        public static void CompressAndWrite(string filePath, string text)
        {
            var inputBytes = Encoding.UTF8.GetBytes(text);
            using var fileStream = new FileStream(filePath, FileMode.Create);
            using var gzip = new GZipStream(fileStream, CompressionMode.Compress);
            gzip.Write(inputBytes, 0, inputBytes.Length);
        }
    }

    //dateTime,company,type,from,to,delay,other
    public class Data
    {
        public required string CreatedAt { get; set; }

        public required List<C_TrainNum> TrainNumDatas { get; set; }

        public class C_TrainNum
        {
            public required string CreatedAt { get; set; }
            public required string TrainNum { get; set; }

            public required List<C_Date> DateDatas { get; set; }

            public class C_Date
            {
                public required string Date { get; set; }

                public required List<C_Single> SingleDatas { get; set; }
                public class C_Single
                {
                    public required DateTime DateTime { get; set; }
                    public required string Company { get; set; }
                    public required string Type { get; set; }
                    public required string From { get; set; }
                    public required string To { get; set; }
                    public required string Delay { get; set; }
                    public required string Other { get; set; }
                }
            }

        }
    }
}