using DAL.Interfaces;
using DAL.Models;
using Dapper;

namespace DAL.Repository;

internal class TasksRepository: ITasksRepository
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public TasksRepository(IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }
    
    public Tasks Create(Tasks tasks)
    {
        using (var connection = _dbConnectionFactory.CreateConnection())
        {
            var sqlQuery = "INSERT INTO Tasks (Title, Description, CreatedAt, IsCompleted) VALUES (@Title, @Description, @CreatedAt, @IsCompleted); SELECT CAST(SCOPE_IDENTITY() as int)";
            int? taskId = connection.Query<int>(sqlQuery, tasks).FirstOrDefault();
            
            if (taskId == null)
            {
                return null;
            }
            
            tasks.Id = taskId.Value;
            return tasks;
        }
    }

    public IEnumerable<Tasks> GetAll()
    {
        using (var connection = _dbConnectionFactory.CreateConnection())
        {
            var sqlQuery = "SELECT * FROM Tasks";
            return connection.Query<Tasks>(sqlQuery);
        }
    }

    public Tasks GetById(int id)
    {
        using (var connection = _dbConnectionFactory.CreateConnection())
        {
            var sqlQuery = "SELECT * FROM Tasks WHERE Id = @Id";
            var task = connection.Query<Tasks>(sqlQuery, new { Id = id }).FirstOrDefault();
            
            return task ?? null;
        }
    }

    public Tasks Update(Tasks tasks)
    {
        using var connection = _dbConnectionFactory.CreateConnection();
    
        var existingTask = connection.QuerySingleOrDefault<Tasks>(
            "SELECT * FROM Tasks WHERE Id = @Id", 
            new { Id = tasks.Id });

        if (existingTask == null)
            return null;

        var sqlQuery = "UPDATE Tasks SET IsCompleted = @IsCompleted WHERE Id = @Id";
    
        connection.Execute(sqlQuery, new 
        { 
            tasks.Id, 
            tasks.IsCompleted 
        });

        return existingTask;
    }

    public Tasks Delete(int id)
    {
        using (var connection =  _dbConnectionFactory.CreateConnection())
        {
            var existingTask = connection.QuerySingleOrDefault<Tasks>(
                "SELECT * FROM Tasks WHERE Id = @Id", new { Id = id });

            if (existingTask == null)
                return null; 

            var sqlQuery = "DELETE FROM Tasks WHERE Id = @Id";
            connection.Execute(sqlQuery, new { Id = id });

            return existingTask;
        }
    }
}