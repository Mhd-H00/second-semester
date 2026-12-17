using System.Text.Json;
using SimpleMenu.Models;

namespace SimpleMenu.Data;

public class PersonStorage
{
    private string _filePath = "./persons.json";

    public void Save(List<Person> persons)
    {
        string json = JsonSerializer.Serialize(persons);
        File.WriteAllText(_filePath, json);
    }

    public List<Person> Load()
    {
        if (!File.Exists(_filePath))
            return new List<Person>();
        string json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<Person>>(json);
    }

    public void Add(Person person)
    {
        List<Person> persons = Load();
        persons.Add(person);
        Save(persons);
    }
}