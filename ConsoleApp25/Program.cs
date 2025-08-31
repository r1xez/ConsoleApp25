using System;
using System.Diagnostics;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
       
        if (args.Length >= 2)
        {
            string filePath = args[0];
            string word = args[1];
            int count = 0;

            try
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine("File not found!");
                    return;
                }

                string text = File.ReadAllText(filePath);

               
                int index = 0;
                while ((index = text.IndexOf(word, index, StringComparison.Ordinal)) != -1)
                {
                    count++;
                    index += word.Length;
                }

                Console.WriteLine($"Word '{word}' occurs {count} times in file '{filePath}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
        else
        {
           
            Console.Write("Enter file path: ");
            string filePath = Console.ReadLine();

            Console.Write("Enter word to search: ");
            string word = Console.ReadLine();

            try
            {
                Process process = new Process();
                process.StartInfo.FileName = Process.GetCurrentProcess().MainModule.FileName; 
                process.StartInfo.Arguments = $"\"{filePath}\" {word}";
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.RedirectStandardOutput = true;

                process.Start();

                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                Console.WriteLine("=== Output from Child Process ===");
                Console.WriteLine(output);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
