using System.Globalization;
using System;
using Spectre.Console;
using System.Diagnostics;
using System.Threading;
using Microsoft.Data.Sqlite;

namespace CodingTracker{
    internal class UserInput
    {
        CodingController codingController = new CodingController();
        internal void MainMenu()
        {
            Console.Clear();
            bool closeApp = false;
            while (!closeApp)
            {
                Console.WriteLine("MAIN MENU");
                Console.WriteLine("What would you like to do?");
                Console.WriteLine("Type 0 to Close Application");
                Console.WriteLine("Type 1 to View All Records.");
                Console.WriteLine("Type 2 to Insert Record.");
                Console.WriteLine("Type 3 to Delete Record.");
                Console.WriteLine("Type 4 to Update Record.");
                Console.WriteLine("--------------------------------------------");

                string commandInput = Console.ReadLine();
                switch (commandInput)
                {
                    case "0":
                            Console.WriteLine("Goodbye!");
                            closeApp = true;
                            Environment.Exit(0);
                            break;
                    case "1":
                        codingController.Get();
                        break;
                    case "2":
                        new UserInput().ProcessAdd();
                        break;
                    case "3":
                        ProcessDelete();
                        break;
                    case "4":
                        ProcessUpdate();
                        break;
                    default:
                        Console.WriteLine("Invalid Input. Please type a number between 1-4.");
                        break;
                }
            }
        }
        private void ProcessAdd()
        {
            var date = GetDate();
            var duration = GetDuration();
            Coding coding = new Coding
            {
                Date = date,
                Duration = duration
            };
            codingController.Post(coding);
        }

        private void ProcessDelete()
        {
            codingController.Get();
            Console.WriteLine("Enter ID to delete:");
            string read = Console.ReadLine();
            while (string.IsNullOrEmpty(read) || !int.TryParse(read, out _) || int.Parse(read) < 0)
            {
                Console.WriteLine("Invalid ID, try again.");
                read = Console.ReadLine();
            }
            var id = int.Parse(read);
            if (id == 0) MainMenu();
            var coding = codingController.GetById(id);
            while (coding is null){
                Console.WriteLine("ID not found.");
                Console.WriteLine("Try again.");
                id = int.Parse(Console.ReadLine());
                if (id == 0) MainMenu();
                coding = codingController.GetById(id);
            }

            codingController.Delete(id);
        }
        private void ProcessUpdate()
        {
            codingController.Get();
            Console.WriteLine("Enter ID to update:");
            string read = Console.ReadLine();
            while (string.IsNullOrEmpty(read) || !int.TryParse(read, out _) || int.Parse(read) < 0)
            {
                Console.WriteLine("Invalid ID, try again.");
                read = Console.ReadLine();
            }
            var id = int.Parse(read);
            if (id == 0) MainMenu();
            var coding = codingController.GetById(id);
            while (coding is null){
                Console.WriteLine("ID not found.");
                id = int.Parse(Console.ReadLine());
                coding = codingController.GetById(id);
            }
            var updating = true;
            while (updating){
                Console.WriteLine("Type D to change date, T for time, S for Save, 0 for menu");
                string choice = Console.ReadLine();

                switch(choice){
                    case "D": coding.Date = GetDate(); codingController.Update(coding); break;
                    case "T": coding.Duration = GetDuration(); codingController.Update(coding); break;
                    case "S": updating = false; break;
                    case "0": updating = false; MainMenu(); break;
                    default: Console.WriteLine("Type 0 to go to main menu!"); break;
                }
            }
        }
        internal string GetDate()
        {
            Console.WriteLine("Please input the date of your session (DD-MM-YY). Type 0 to return to the main menu");
            string input = Console.ReadLine();
            if (input == "0") MainMenu();
            while (!Helper.IsValidDate(input))
            {
                Console.WriteLine("Invalid date, try again.");
                input = Console.ReadLine();
            }
            return input;
        }
        internal string GetDuration()
        {
            var Live = false;
            Console.WriteLine("Live? (y/n)");
            if (Console.ReadLine() == "y") Live = true;
            if (Live)
            {
                Console.WriteLine("Press 0 to stop, 1 to pause, or 2 to see current time");
                Stopwatch sw = new Stopwatch();
                sw.Start();
                while (Live)
                {
                    var input = Console.ReadLine();
                    if (input == "0") Live = false;
                    else if (input == "1") sw.Stop();
                    else if (input == "2") Console.WriteLine("Current time: " + FormatDuration(sw.Elapsed));
                    else Console.WriteLine("That don't work");

                }
                return FormatDuration(sw.Elapsed);
            }
            else{
                Console.WriteLine("Please input the duration of your session today (hh:mm). Type 0 to return to the main menu");
                string duration = Console.ReadLine();
                if (duration == "0") MainMenu();
                while (!Helper.IsValidDuration(duration))
                {
                    Console.WriteLine("Invalid duration, try again.");
                    duration = Console.ReadLine();
                    if (duration == "0") MainMenu();
                }
                return duration;
            }
            
        }

        private static string FormatDuration(TimeSpan duration)
        {
            return $"{(int)duration.TotalHours:00}:{duration.Minutes:00}";
        }
    }
}