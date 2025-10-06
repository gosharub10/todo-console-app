using Todo.Interfaces;

namespace Todo;

public static class Run
{
    public static void Start(ITasksServices tasksService)
    {
        while (true)
        {
            Menu();
            var choice =  Console.ReadLine();

            switch (choice)
            {
                case "1":
                    tasksService.AddTask();
                    break;
                case "2":
                    tasksService.GetTasks();
                    break;
                case "3":
                    tasksService.UpdateTask();
                    break;
                case "4":
                    tasksService.DeleteTask();
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Такого нету!!!");
                    break;
            }
            
            Console.ReadKey();
            Console.Clear();
        }
    }

    private static void Menu()
    {
        Console.WriteLine("1. Добавление задачи");
        Console.WriteLine("2. Просмотр задач");
        Console.WriteLine("3. Обновление статуса задачи");
        Console.WriteLine("4. Удаление задачи");
        Console.WriteLine("5. Выход");
    }
}