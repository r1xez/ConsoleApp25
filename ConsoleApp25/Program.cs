using System;
using System.Diagnostics;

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

            
            process.WaitForExit();

            
            Console.WriteLine($"Process exited with code: {process.ExitCode}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
