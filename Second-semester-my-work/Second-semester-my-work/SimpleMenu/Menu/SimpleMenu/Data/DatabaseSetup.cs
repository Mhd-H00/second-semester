using MySql.Data.MySqlClient;

namespace SimpleMenu.Data;

public static class DatabaseSetup
{
    private static readonly string ConnectionString = System.Environment.GetEnvironmentVariable("SIMPLEMENU_CONNECTION_STRING") ?? throw new System.InvalidOperationException("Set SIMPLEMENU_CONNECTION_STRING.");

    public static MySqlConnection GetConnection()
    {
        
        return new MySqlConnection(ConnectionString);
        
        
    }
}