using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create a list to hold our tasks
            List<Task> tasks = new List<Task>();
            Console.WriteLine("Welcome to your To-Do List!");
            bool running = true;
            while (running == true)
            {
                // --- SHOW MENU ---
                Console.WriteLine();
                Console.WriteLine("=== TO-DO LIST MENU ===");
                Console.WriteLine("1. Add a task");
                Console.WriteLine("2. Show all tasks");
                Console.WriteLine("3. Complete a task");
                Console.WriteLine("4. Exit");
                Console.Write("Choose an option: ");
                // --- READ USER INPUT ---
                string choice = Console.ReadLine();
                // --- HANDLE THE CHOICE ---
                if (choice == "1")
                {
                    // Option 1: Add a task
                    Console.Write("Enter task description: ");
                    string description = Console.ReadLine();
                    Task newTask = new Task(description);
                    tasks.Add(newTask);
                    Console.WriteLine("Task added successfully! ");
                }
                else if (choice == "2")
                {
                    // Option 2: Show all tasks
                    if (tasks.Count == 0)
                    {
                        Console.WriteLine("No tasks yet. Add one first!");
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("--- YOUR TASKS ---");
                        for (int i = 0; i < tasks.Count; i++)
                        {
                            Console.Write((i + 1) + ". ");
                            tasks[i].ShowInfo();
                        }
                    }
                }
                else if (choice == "3")
                {
                    // Option 3: Complete a task
                    if (tasks.Count == 0)
                    {
                        Console.WriteLine("No tasks to complete!");
                    }
                    else
                    {
                        Console.Write("Enter the task number to complete: ");
                        string input = Console.ReadLine();
                        int taskNumber = int.Parse(input);
                        int index = taskNumber - 1;
                        if (index >= 0 && index < tasks.Count)
                        {
                            tasks[index].MarkCompleted();
                            Console.WriteLine("Task completed! 🎉");
                        }
                        else
                        {
                            Console.WriteLine("Invalid task number!");
                        }
                    }
                }
                else if (choice == "4")
                {
                    // Option 4: Exit
                    Console.WriteLine("Goodbye!");
                    running = false;
                }
                else
                {
                    // Invalid option
                    Console.WriteLine("Invalid option. Please try again.");
                }
            }
        }
    }
}