using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CommandCenter_part4
{
    internal class CommandCenter
    {
        public string UserName { get; private set; }
        public bool IsOperational { get; private set; }
        public int CommandsProcessed { get; private set; }

        private readonly List<string> CommandHistory;

        public CommandCenter()
        {
            UserName = "Guest";
            IsOperational = true;
            CommandsProcessed = 0;
            CommandHistory = new List<string>();
        }

        public void Run()
        {
            Console.WriteLine("Welcome to the Command Center!");
            Console.WriteLine("Type 'help' to see available commands.\n");

            while (IsOperational)
            {
                Console.Write("\nEnter a command: ");
                string input = Console.ReadLine()?.ToLower() ?? "";

                CommandHistory.Add(input);
                CommandsProcessed++;

                switch (input)
                {
                    case "help":
                        ShowHelp();
                        break;

                    case "set_name":
                        SetUserName();
                        break;

                    case "status":
                        ShowStatus();
                        break;

                    case "history":
                        ShowHistory();
                        break;

                    case "save":
                        SaveLogAsync().Wait();
                        break;

                    case "exit":
                        Console.WriteLine($"Goodbye, {UserName}! See you next time.");
                        IsOperational = false;
                        break;

                    default:
                        Console.WriteLine("Invalid command. Type 'help' for a list of commands.");
                        break;
                }
            }
        }

        private void ShowHelp()
        {
            Console.WriteLine("\nAvailable commands:");
            Console.WriteLine("help      - Show this help menu");
            Console.WriteLine("set_name  - Change your username");
            Console.WriteLine("status    - Show system status");
            Console.WriteLine("history   - Show previous commands");
            Console.WriteLine("save      - Save command history to file");
            Console.WriteLine("exit      - Exit the program");
        }

        private void SetUserName()
        {
            Console.Write("Enter new username: ");
            string newName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newName))
            {
                UserName = newName;
                Console.WriteLine("Username updated successfully!");
            }
            else
            {
                Console.WriteLine("Invalid name. Username not changed.");
            }
        }

        private void ShowStatus()
        {
            Console.WriteLine("\n--- System Status ---");
            Console.WriteLine($"User: {UserName}");
            Console.WriteLine($"Operational: {IsOperational}");
            Console.WriteLine($"Commands processed: {CommandsProcessed}");
        }

        private void ShowHistory()
        {
            Console.WriteLine("\n--- Command History ---");
            if (CommandHistory.Count == 0)
            {
                Console.WriteLine("No commands entered yet.");
                return;
            }

            foreach (var cmd in CommandHistory)
            {
                Console.WriteLine(cmd);
            }
        }

        private async Task SaveLogAsync()
        {
            string fileName = "CommandLog.txt";
            using (var writer = new StreamWriter(fileName, false))
            {
                foreach (var cmd in CommandHistory)
                {
                    await writer.WriteLineAsync(cmd);
                }
            }
            Console.WriteLine($"Command history saved to {fileName}");
        }
    }
}