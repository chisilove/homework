using System;
using System.Collections.Generic;

namespace TodoListApp
{
    public enum TaskStatus
    {
        NotStarted,  
        InProgress,  
        Completed,   
        Deferred  
    }

    public class Task
    {
        public string Title { get; set; }      
        public string Description { get; set; } 
        public TaskStatus Status { get; set; } 

        public Task(string title, string description)
        {
            Title = title;
            Description = description;
            Status = TaskStatus.NotStarted; 
        }

        public void ChangeStatus(TaskStatus newStatus)
        {
            Status = newStatus;
            Console.WriteLine($"Статус завдання \"{Title}\" змінено на: {newStatus}");
        }

        public override string ToString()
        {
            return $"[{Status}] {Title}: {Description}";
        }
    }

    public class TaskManager
    {
        private List<Task> tasks = new List<Task>();

        public void AddTask(string title, string description)
        {
            tasks.Add(new Task(title, description));
            Console.WriteLine($"завдання \"{title}\" додано");
        }

        public void ShowTasksByStatus(TaskStatus status)
        {
            Console.WriteLine($"\nзавдання зі статусом: {status}");
            
            bool found = false;
            foreach (var task in tasks)
            {
                if (task.Status == status)
                {
                    Console.WriteLine(task);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Завдань з таким статусом нема");
            }
        }

        public void ShowAllTasks()
        {
            Console.WriteLine("\nВсі таски");
            if (tasks.Count == 0)
            {
                Console.WriteLine("список пустий");
                return;
            }

            foreach (var task in tasks)
            {
                Console.WriteLine(task);
            }
        }
        
        public Task FindTaskByTitle(string title)
        {
            return tasks.Find(t => t.Title.ToLower() == title.ToLower());
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var manager = new TaskManager();

            manager.AddTask("вивчити раст", "прочитати главу про класи");
            manager.AddTask("зробити домашку без дедлайну", "зробити завдання 6");
            manager.AddTask("купити слона", "Заїхати в магазин на слоні");

            var task1 = manager.FindTaskByTitle("Вивчити");
            if (task1 != null) task1.ChangeStatus(TaskStatus.InProgress);

            var task2 = manager.FindTaskByTitle("Купити");
            if (task2 != null) task2.ChangeStatus(TaskStatus.Completed);

            // Меню програми
            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("\nto do list");
                Console.WriteLine("1. показати всі завдання");
                Console.WriteLine("2. показати не початі (NotStarted)");
                Console.WriteLine("3. показати в процесі (InProgress)");
                Console.WriteLine("4. показати закінчені (Completed)");
                Console.WriteLine("5. показати відкладені (Deferred)");
                Console.WriteLine("6. вихід");
                Console.Write("виберіть пункт: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        manager.ShowAllTasks();
                        break;
                    case "2":
                        manager.ShowTasksByStatus(TaskStatus.NotStarted);
                        break;
                    case "3":
                        manager.ShowTasksByStatus(TaskStatus.InProgress);
                        break;
                    case "4":
                        manager.ShowTasksByStatus(TaskStatus.Completed);
                        break;
                    case "5":
                        manager.ShowTasksByStatus(TaskStatus.Deferred);
                        break;
                    case "6":
                        isRunning = false;
                        Console.WriteLine("програма завершена");
                        break;
                    default:
                        Console.WriteLine("неправильний вибір");
                        break;
                }
            }
            
            Console.ReadKey();
        }
    }
}