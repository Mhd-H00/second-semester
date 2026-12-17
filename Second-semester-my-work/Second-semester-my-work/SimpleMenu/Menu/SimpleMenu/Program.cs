using Dumpify;
using SimpleMenu.Data;
using SimpleMenu.Models;
using SimpleMenu.Services;

PersonStorage storage = new();

IPersonRepository repository = new PersonRepositoryDb();
Menu menu = new Menu();

menu.AddItem(new MenuItem("Lag person", CreateUser));
menu.AddItem(new MenuItem("Vis Alle Personer", ShowPersons));
menu.AddItem(new MenuItem("Slett person", DeletePerson));
menu.AddItem(new MenuItem("Avslutt", Exit));

menu.Run();


void CreateUser()
{
    Console.WriteLine("Navn: ");
    string name = Console.ReadLine() ?? "";

    Console.WriteLine("Alder: ");
    int age = int.Parse(Console.ReadLine() ?? "0");

    Person person = new Person { Name = name, Age = age };

    repository.Add(person);

    Console.WriteLine($"Lagret: {person.Name}, {person.Age} år.");
}

void ShowPersons()
{
    List<Person> persons = repository.GetAll();

    if (persons.Count == 0)
    {
        Console.WriteLine("Ingen personer funnet...");
        return;
    }

    persons.Dump();
    
}

void DeletePerson()
{
    List<Person> persons = repository.GetAll();
    if (persons.Count == 0)
    {
        Console.WriteLine("Ingen personer å slette...");
    }

    persons.Dump();
    
    Console.WriteLine("\nSkriv ID på Person som skal slettes:");
    if (int.TryParse(Console.ReadLine(), out int id))
    {
        
        repository.Delete(id);
        Console.WriteLine($" Person med ID {id} er slettet");
    }

    else
    {
        Console.WriteLine("Ugyldig ID.");
        
    }
}

void Exit()
{
    Environment.Exit(0);
}

