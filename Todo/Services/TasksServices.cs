using DAL.Interfaces;
using DAL.Models;
using Microsoft.IdentityModel.Tokens;
using Todo.Interfaces;

namespace Todo.Services;

public class TasksServices : ITasksServices
{
    private readonly ITasksRepository _tasksRepository;

    public TasksServices(ITasksRepository tasksRepository)
    {
        _tasksRepository = tasksRepository;
    }

    public void AddTask()
    {
        Console.Clear();
        Console.WriteLine("|ДОБАВЛЕНИЕ НОВОЙ ЗАДАЧИ|");
            
        Console.Write("Введите заголовок задачи: ");
        var title = Console.ReadLine();

        Console.Write("Введите описание задачи: ");
        var description = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Заголовок не может быть пустым!");
            return;
        }

        var task = new Tasks 
        { 
            Title = title, 
            Description = description,
        };

        var addedTask = _tasksRepository.Create(task);
        Console.WriteLine($"Задача успешно добавлена с ID: {addedTask.Id}");
    }

    public void UpdateTask()
    {
        Console.Clear();
        Console.WriteLine("|ОБНОВЛЕНИЕ СОСТОЯНИЯ ЗАДАЧИ|");
            
        GetTasks();
            
        Console.Write("Введите ID задачи для обновления: ");
        if (!int.TryParse(Console.ReadLine(), out int taskId))
        {
            Console.WriteLine("Неверный формат ID!");
            return;
        }

        var task = _tasksRepository.GetById(taskId);
        if (task == null)
        {
            Console.WriteLine($"Задача с ID {taskId} не найдена!");
            return;
        }

        Console.WriteLine($"Текущий статус: {(task.IsCompleted ? "Выполнена" : "Не выполнена")}");
        Console.Write("Новый статус (1 - Выполнена, 2 - Не выполнена): ");
        var statusChoice = Console.ReadLine();

        bool newStatus;
        switch (statusChoice)
        {
            case "1":
                newStatus = true;
                break;
            case "2":
                newStatus = false;
                break;
            default:
                Console.WriteLine("Неверный выбор статуса!");
                return;
        }

        task.IsCompleted = newStatus;
        _tasksRepository.Update(task);
            
        Console.WriteLine($"Статус задачи {taskId} обновлен на: {(newStatus ? "Выполнена" : "Не выполнена")}");
    }

    public void DeleteTask()
    {
        Console.Clear();
        Console.WriteLine("|УДАЛЕНИЕ ЗАДАЧИ|");
            
        GetTasks();
            
        Console.Write("Введите ID задачи для удаления: ");
        if (!int.TryParse(Console.ReadLine(), out int taskId))
        {
            Console.WriteLine("Неверный формат ID!");
            return;
        }

        var task = _tasksRepository.GetById(taskId);
        if (task == null)
        {
            Console.WriteLine($"Задача с ID {taskId} не найдена!");
            return;
        }

        _tasksRepository.Delete(taskId);
        Console.WriteLine($"Задача {taskId} успешно удалена!");
    }

    public void GetTasks()
    {
        Console.Clear();
        Console.WriteLine("|ВСЕ ЗАДАЧИ|");
            
        var tasks = _tasksRepository.GetAll().ToList();
            
        if (!tasks.Any())
        {
            Console.WriteLine("Задачи не найдены.");
        }
        else
        {
            foreach (var task in tasks)
            {
                var status = task.IsCompleted ? "[x]" : "[ ]";
                Console.WriteLine($"{task.Id}. {status} {task.Title}");
                if (!string.IsNullOrEmpty(task.Description))
                {
                    Console.WriteLine($"   Описание: {task.Description}");
                }
                Console.WriteLine($"   Создана: {task.CreatedAt:dd.MM.yyyy HH:mm}");
                Console.WriteLine(new string('-', 50));
            }
        }
    }
}