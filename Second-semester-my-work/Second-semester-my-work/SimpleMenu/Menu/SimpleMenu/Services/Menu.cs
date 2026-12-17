using SimpleMenu.Models;

namespace SimpleMenu.Services;

public class Menu
{
    private readonly List<MenuItem> _items = [];
    private int _selectedIndex = 0;

    public void AddItem(MenuItem item)
    {
        _items.Add(item);
    }

    private void MoveUp()
    {
        _selectedIndex--;
        if (_selectedIndex < 0)
            _selectedIndex = _items.Count - 1;
    }

    private void MoveDown()
    {
        _selectedIndex++;
        if (_selectedIndex >= _items.Count)
            _selectedIndex = 0;
    }

    public int GetSelectedIndex()
    {
        return _selectedIndex;
    }

    private void Render()
    {
        Console.Clear();

        for (int i = 0; i < _items.Count; i++)
        {
            if (i == _selectedIndex)
            {
                Console.WriteLine($"{i + 1} [X] {_items[i].Label}");
            }
            else
            {
                Console.WriteLine($"{i + 1} [ ] {_items[i].Label}");
            }
        }
    }

    public void Run()
    {
        Console.CursorVisible = false;

        while (true)
        {
            Render();

            ConsoleKeyInfo key = Console.ReadKey(true);

            switch (key.Key)
            {
                case (ConsoleKey.UpArrow or ConsoleKey.W):
                    MoveUp();
                    break;
                case ConsoleKey.DownArrow:
                    MoveDown();
                    break;
                case ConsoleKey.Enter:
                    Console.Clear();
                    _items[_selectedIndex].Action();
                    Console.WriteLine("\nTrykk en tast for å fortsette..");
                    Console.ReadKey(true);
                    break;
            }
        }
    }
}