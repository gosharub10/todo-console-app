using DAL.Models;

namespace DAL.Interfaces;

public interface ITasksRepository
{
    Tasks Create(Tasks tasks);
    IEnumerable<Tasks> GetAll();
    Tasks GetById(int id);
    Tasks Update(Tasks tasks);
    Tasks Delete(int id);
}