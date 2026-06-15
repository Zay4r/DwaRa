using MessengerLogger.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    var configuredConnection = builder.Configuration.GetConnectionString("Default");
    var connectionString = string.IsNullOrWhiteSpace(configuredConnection)
        ? $"Data Source={Path.Combine(builder.Environment.ContentRootPath, "messenger.db")}"
        : configuredConnection.Replace("Data Source=messenger.db",
            $"Data Source={Path.Combine(builder.Environment.ContentRootPath, "messenger.db")}");

    options.UseSqlite(connectionString);
});

var app = builder.Build();

// Auto-apply migrations on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!TableExists(db, "Customers") || !TableExists(db, "Messages"))
    {
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();
    }
    else
    {
        db.Database.Migrate();
    }
}

app.MapControllers();
app.Run();

static bool TableExists(AppDbContext db, string tableName)
{
    var connection = db.Database.GetDbConnection();
    var shouldClose = connection.State == System.Data.ConnectionState.Closed;

    if (shouldClose)
        connection.Open();

    try
    {
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = $tableName";

        var parameter = command.CreateParameter();
        parameter.ParameterName = "$tableName";
        parameter.Value = tableName;
        command.Parameters.Add(parameter);

        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }
    finally
    {
        if (shouldClose)
            connection.Close();
    }
}
