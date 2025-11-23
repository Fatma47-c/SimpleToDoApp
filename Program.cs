namespace SimpleToDoApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TaskManager manager = new TaskManager();

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n=== Simple Todo App ===");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("1) Gorev ekle");
                Console.WriteLine("2) Gorevleri listele");
                Console.WriteLine("3) Gorevi tamamla");
                Console.WriteLine("4) Gorev sil");
                Console.WriteLine("0) Cikis");
                Console.ResetColor();
                Console.Write("Secim: ");

                string choice = Console.ReadLine() ?? "";
                switch (choice)
                {
                    case "1":
                        Console.Write("Gorev basligi: ");
                        string title = Console.ReadLine() ?? "";
                        manager.AddTask(title);
                        Console.WriteLine("Gorev eklendi.");
                        break;

                    case "2":
                        manager.ListTasks();
                        break;

                    case "3":
                        Console.Write("Tamamlanacak gorev id: ");
                        int idComplete = Convert.ToInt32(Console.ReadLine());
                        manager.CompleteTask(idComplete);
                        break;

                    case "4":
                        Console.Write("Silinecek gorev id: ");
                        int idDelete = Convert.ToInt32(Console.ReadLine());
                        manager.DeleteTask(idDelete);
                        break;

                    case "0":
                        return;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Gecersiz secim!");
                        Console.ResetColor();
                        break;
                }
            }
        }
    }
}
