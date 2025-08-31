using System;
using System.Diagnostics;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter program to run (for example: notepad): ");
        string program = Console.ReadLine();

        try
        {
            Process process = new Process();
            process.StartInfo.FileName = program;
            process.Start();

            Console.WriteLine("Choose action:");
            Console.WriteLine("1 - Wait for process to exit and show exit code");
            Console.WriteLine("2 - Kill the process immediately");
            Console.Write("Your choice: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.WriteLine("Waiting for process to exit...");
                process.WaitForExit();
                Console.WriteLine($"Process exited with code: {process.ExitCode}");
            }
            else if (choice == "2")
            {
                Console.WriteLine("Killing process...");
                process.Kill();  
                process.WaitForExit(); 
                Console.WriteLine($"Process was killed. Exit code: {process.ExitCode}");
            }
            else
            {
                Console.WriteLine("Invalid choice!");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
