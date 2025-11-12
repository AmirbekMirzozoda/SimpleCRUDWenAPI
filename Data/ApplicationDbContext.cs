using Npgsql;
using WebAPI.Models;

namespace WebAPI.Data;

public class ApplicationDbContext(MyApplicationConfig config)
{
    public NpgsqlConnection Connection()
    {
        return new NpgsqlConnection(config.DbConnectionString);
    }
    
    public NpgsqlConnection GetTestConnection()
    {
        return new NpgsqlConnection(config.TestDbConnectionString);
    }
}