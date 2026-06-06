using System;
using System.IO;

namespace ModulnaRobotaPD21
{
    public delegate string TextOperation(string text);

    class Task1
    {
        public static void ProcessFile(string inputPath, string outputPath, TextOperation operation)
        {
            string content = File.ReadAllText(inputPath);
            string result = operation(content);
            File.AppendAllText(outputPath, result + Environment.NewLine);
        }
    }

    public class MessageEventArgs : EventArgs { public string Message { get; set; } }

    public class MessagePublisher
    {
        public event EventHandler<MessageEventArgs> OnMessageSent;
        public void Send(string message)
        {
            OnMessageSent?.Invoke(this, new MessageEventArgs { Message = message });
        }
    }

    public class FileLogger
    {
        private string _path;
        public FileLogger(string path) { _path = path; }
        public void Log(object sender, MessageEventArgs e)
        {
            string entry = $"[{DateTime.Now:HH:mm:ss}] {e.Message}";
            File.AppendAllText(_path, entry + Environment.NewLine);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            baseDir = Directory.GetParent(baseDir).Parent.Parent.Parent.FullName;

            string inputFile = Path.Combine(baseDir, "textPD23.txt");
            string outputFile = Path.Combine(baseDir, "resultPD23.txt");
            string logFile = Path.Combine(baseDir, "logPD23.txt");

            File.WriteAllText(inputFile, "це приклад тексту для обробки");

            TextOperation toUpper = t => t.ToUpper();
            TextOperation countChars = t => $"Кількість символів: {t.Length}";
            TextOperation countWords = t => $"Кількість слів: {t.Split(' ').Length}";

            Task1.ProcessFile(inputFile, outputFile, toUpper);
            Task1.ProcessFile(inputFile, outputFile, countChars);
            Task1.ProcessFile(inputFile, outputFile, countWords);

            Console.WriteLine("Завдання 1 виконано. Результати у файлі resultPD23.txt");

            var publisher = new MessagePublisher();
            var logger = new FileLogger(logFile);
            publisher.OnMessageSent += logger.Log;

            Console.WriteLine("Завдання 2: Введіть текст 4 рази:");
            for (int i = 0; i < 4; i++)
            {
                Console.Write($"{i + 1}: ");
                string input = Console.ReadLine();
                publisher.Send(input);
            }
            Console.WriteLine("Завдання 2 виконано. Логи у файлі logPD23.txt");
        }
    }
}