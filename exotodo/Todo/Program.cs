using System;
using System.Collections.Generic;

namespace TodoListApp
{

    struct TaskItem
    {
        public string Name;
        public bool IsDone;
        public TaskItem(string name)
        {
            Name = name;
            IsDone = false;
        }
        class Program
        {
            static void Main(string[] args)
            {
                List<TaskItem> tasks = new List<TaskItem>();
                while (true)
                {
                    Console.WriteLine("=============================");
                    Console.WriteLine("Todo List Application");
                    Console.WriteLine("1. Add Task");
                    Console.WriteLine("2. View Tasks");
                    Console.WriteLine("3. Mark Task as Done");
                    Console.WriteLine("4. Exit");
                    Console.WriteLine("=============================");
                    Console.Write("Choose an option: ");
                    string choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine("Enter Task Name: ");
                            string taskName = Console.ReadLine();
                            taskName = taskName.Trim();
                            if (taskName.Length < 5)
                            {
                                Console.WriteLine("Task name must be at least 5 characters long.");
                                break;
                            }
                            taskName = taskName.ToLower();
                            bool exists = false;
                            foreach (var t in tasks)
                            {
                                if (t.Name == taskName)
                                {
                                    exists = true;
                                    break;
                                }
                            }
                            if (exists)
                            {
                                Console.WriteLine("Task already exists!");
                                break;
                            }
                            tasks.Add(new TaskItem(taskName));
                            Console.WriteLine($"Task {taskName} Added!");

                            break;
                        case "2":
                            Console.WriteLine("==============================");
                            Console.WriteLine("Task List:");
                            for (int i = 0; i < tasks.Count; i++)
                            {
                                string status = tasks[i].IsDone ? "[Done]" : "[Not Done]";
                                Console.WriteLine($"{i + 1}.{tasks[i].Name}{status}");
                            }
                            break;
                        case "3":
                            Console.WriteLine("Enter task number to mark as done: ");
                            if (int.TryParse(Console.ReadLine(), out int taskNumber) && taskNumber > 0 && taskNumber <= tasks.Count)
                            {
                                TaskItem task = tasks[taskNumber - 1];
                                task.IsDone = true;
                                tasks[taskNumber - 1] = task;
                            }
                            else
                            {
                                Console.WriteLine("Invalide task number !");
                            }
                            break;
                        case "4":
                            return;
                        default:
                            Console.WriteLine("Invalid Option. Try again.");
                            break;
                    }
                }
            }

        }
    }
}
