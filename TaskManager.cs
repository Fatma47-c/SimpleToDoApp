using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleToDoApp
{
    internal class TaskManager
    {
        private List<TaskItem> tasks = new List<TaskItem>();
        private int nextId = 1;

        public void AddTask(string title)
        {
            var task = new TaskItem(nextId, title);
            tasks.Add(task);
            nextId++;
        }

        public void ListTasks()
        {
            if (tasks.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("Henuz gorev yok.");
                Console.ResetColor();
                return;
            }

            foreach (var t in tasks)
            {
                if (t.IsDone)
                    Console.ForegroundColor = ConsoleColor.Green;
                else
                    Console.ForegroundColor = ConsoleColor.DarkGray;

                string status = t.IsDone ? "[Tamamlandi]" : "[Bekliyor]";
                Console.WriteLine($"{t.Id}. {t.Title} {status}");

                Console.ResetColor();
            }

        }

        public void CompleteTask(int id)
        {
            TaskItem? task = tasks.Find(t => t.Id == id);
            if (task != null)
            {
                task.IsDone = true;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Gorev tamamlandi olarak isaretlendi.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Gorev bulunamadi.");
                Console.ResetColor();
            }
        }

        public void DeleteTask(int id)
        {
            TaskItem? task = tasks.Find(t => t.Id == id);
            if (task != null)
            {
                tasks.Remove(task);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Gorev silindi.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Gorev bulunamadi.");
                Console.ResetColor();
            }
        }
    }
}
