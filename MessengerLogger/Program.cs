using MessengerLogger.Data;
using MessengerLogger.Services.Orders;
using MessengerLogger.Services.Orders.Extractors;
using MessengerLogger.Services.Orders.Interfaces;
using MessengerLogger.Services.Orders.Strategies;
using MessengerLogger.Services.Orders.Writers;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IOrderInfoExtractor, DirectLineOrderInfoExtractor>();
builder.Services.AddScoped<IOrderWriter, DbOrderWriter>();
builder.Services.AddScoped<IOrderConfirmationStrategy, ReplyConfirmOrderStrategy>();
builder.Services.AddScoped<IOrderConfirmationStrategy, PastedConfirmOrderStrategy>();
builder.Services.AddScoped<IOrderConfirmationStrategy, ReactionConfirmOrderStrategy>();
builder.Services.AddScoped<IOrderConfirmationStrategyFactory, OrderConfirmationStrategyFactory>();
builder.Services.AddScoped<PaymentImageMarker>();
builder.Services.AddScoped<OrderConfirmationProcessor>();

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
        try
        {
            db.Database.Migrate();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"EF migration skipped because the existing SQLite schema could not be migrated automatically: {ex.Message}");
        }
    }

    EnsureRuntimeSchema(db);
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

static void EnsureRuntimeSchema(AppDbContext db)
{
    EnsureColumn(db, "Messages", "ReplyToMid", "TEXT");
    EnsureColumn(db, "Messages", "IsPaymentImage", "INTEGER NOT NULL DEFAULT 0");
    EnsureColumn(db, "Messages", "PaymentMarkedByMessageId", "INTEGER");
    EnsureColumn(db, "Messages", "PaymentMarkedAt", "TEXT");

    if (!TableExists(db, "Orders"))
    {
        db.Database.ExecuteSqlRaw("""
            CREATE TABLE "Orders" (
                "Id" INTEGER NOT NULL CONSTRAINT "PK_Orders" PRIMARY KEY AUTOINCREMENT,
                "CustomerId" INTEGER NOT NULL,
                "SourceMessageId" INTEGER NULL,
                "ConfirmationMessageId" INTEGER NULL,
                "ConfirmationType" TEXT NOT NULL,
                "RecipientName" TEXT NULL,
                "PhoneNumber" TEXT NULL,
                "AddressLine" TEXT NULL,
                "Product" TEXT NULL,
                "Total" TEXT NULL,
                "Remark" TEXT NULL,
                "PaymentImageUrl" TEXT NULL,
                "RawCustomerInfo" TEXT NOT NULL,
                "ConfirmedAt" TEXT NOT NULL,
                "CreatedAt" TEXT NOT NULL,
                CONSTRAINT "FK_Orders_Customers_CustomerId" FOREIGN KEY ("CustomerId") REFERENCES "Customers" ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_Orders_Messages_ConfirmationMessageId" FOREIGN KEY ("ConfirmationMessageId") REFERENCES "Messages" ("Id") ON DELETE SET NULL,
                CONSTRAINT "FK_Orders_Messages_SourceMessageId" FOREIGN KEY ("SourceMessageId") REFERENCES "Messages" ("Id") ON DELETE SET NULL
            );
            """);
    }
    else
    {
        EnsureColumn(db, "Orders", "SourceMessageId", "INTEGER");
        EnsureColumn(db, "Orders", "ConfirmationMessageId", "INTEGER");
        EnsureColumn(db, "Orders", "Product", "TEXT");
        EnsureColumn(db, "Orders", "Total", "TEXT");
        EnsureColumn(db, "Orders", "Remark", "TEXT");
    }

    db.Database.ExecuteSqlRaw("""
        CREATE INDEX IF NOT EXISTS "IX_Messages_CustomerId_IsPaymentImage_PaymentMarkedAt"
        ON "Messages" ("CustomerId", "IsPaymentImage", "PaymentMarkedAt");
        """);

    db.Database.ExecuteSqlRaw("""
        CREATE INDEX IF NOT EXISTS "IX_Orders_CustomerId_ConfirmedAt"
        ON "Orders" ("CustomerId", "ConfirmedAt");
        """);

    db.Database.ExecuteSqlRaw("""
        CREATE INDEX IF NOT EXISTS "IX_Orders_ConfirmationMessageId"
        ON "Orders" ("ConfirmationMessageId");
        """);

    db.Database.ExecuteSqlRaw("""
        CREATE INDEX IF NOT EXISTS "IX_Orders_SourceMessageId"
        ON "Orders" ("SourceMessageId");
        """);
}

static void EnsureColumn(AppDbContext db, string tableName, string columnName, string columnDefinition)
{
    if (ColumnExists(db, tableName, columnName))
        return;

    var sql = "ALTER TABLE \"" + tableName + "\" ADD COLUMN \"" + columnName + "\" " + columnDefinition;
    db.Database.ExecuteSqlRaw(sql);
}

static bool ColumnExists(AppDbContext db, string tableName, string columnName)
{
    var connection = db.Database.GetDbConnection();
    var shouldClose = connection.State == System.Data.ConnectionState.Closed;

    if (shouldClose)
        connection.Open();

    try
    {
        using var command = connection.CreateCommand();
        command.CommandText = $"PRAGMA table_info(\"{tableName}\")";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            if (string.Equals(reader.GetString(1), columnName, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }
    finally
    {
        if (shouldClose)
            connection.Close();
    }
}
