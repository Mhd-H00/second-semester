using SimpleMenu.Models;
using Dapper;

namespace SimpleMenu.Data;

public class PersonRepositoryDb : IPersonRepository
{
    public void Add(Person person)
    {
        using  var connection = DatabaseSetup.GetConnection();
        
        var sql = "INSERT INTO Persons (Name, Age) VALUES (@Name, @Age)";
        
        connection.Execute(sql, person);
        
    }
    

    public List<Person> GetAll()
    {
        using var  connection = DatabaseSetup.GetConnection();
        
        var sql = "SELECT * FROM Persons";

        return connection.Query<Person>(sql).ToList();
    }

    public Person? GetById(int id)
    {
        using var connection = DatabaseSetup.GetConnection();
        
        var sql = "SELECT * FROM Persons WHERE Id = @Id";
        
        return connection.QuerySingleOrDefault<Person>(sql, param: new { Id = id});
    }

    public void Update(Person person)
    {
        using var connection = DatabaseSetup.GetConnection();
        
        var sql = "UPDATE Persons SET Name = @Name, Age = @Age WHERE Id = @Id";
        
        connection.Execute(sql, person);
    }

    public void Delete(int id)
    {
        using var connection = DatabaseSetup.GetConnection();
        
        var sql = "DELETE FROM Persons WHERE Id = @Id";
        
        connection.Execute(sql, param: new { Id = id });
    }
}