using Npgsql;

namespace Infrastructure.Data;

public class DataContext
{
    const string connectionstring = "Server=localhost;Database=online_store;Username=postgres;Password=america2025";
    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(connectionstring);
    }
}
