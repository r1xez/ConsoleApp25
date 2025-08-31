using System;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        
        if (args.Length >= 3)
        {
            int num1 = int.Parse(args[0]);
            int num2 = int.Parse(args[1]);
            string op = args[2];
            int result = 0;

            switch (op)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "*":
                    result = num1 * num2;
                    break;
                case "/":
                    result = num2 != 0 ? num1 / num2 : 0;
                    break;
                default:
                    Console.WriteLine("Unknown operation!");
                    return;
            }

            Console.WriteLine($"Arguments: {num1}, {num2}, {op}");
            Console.WriteLine($"Result: {result}");
        }
        else
        {
            
            Console.Write("Enter first number: ");
            string num1 = Console.ReadLine();

            Console.Write("Enter second number: ");
            string num2 = Console.ReadLine();

            Console.Write("Enter operation (+, -, *, /): ");
            string op = Console.ReadLine();

            try
            {
                Process process = new Process();
                process.StartInfo.FileName = Process.GetCurrentProcess().MainModule.FileName; 
                process.StartInfo.Arguments = $"{num1} {num2} {op}";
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
