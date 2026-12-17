namespace SimpleMenu.Models;

public class MenuItem(string label, Action action)
{
    public string Label { get; } = label;
    public Action Action { get; } = action;
}