namespace Todo.Interfaces;

public interface ITasksServices
{
    void AddTask();
    void UpdateTask();
    void DeleteTask();
    void GetTasks();
}