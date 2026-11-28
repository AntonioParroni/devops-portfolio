using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Read database connection string
var connectionString =
    builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException(
        "Database connection string is missing."
    );

// Register PostgreSQL data source
builder.Services.AddSingleton(
    NpgsqlDataSource.Create(connectionString)
);

var app = builder.Build();

// Create database table at startup
await using (var scope = app.Services.CreateAsyncScope())
{
    var dataSource = scope.ServiceProvider
        .GetRequiredService<NpgsqlDataSource>();

    await using var command = dataSource.CreateCommand("""
        CREATE TABLE IF NOT EXISTS tasks (
            id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            title VARCHAR(200) NOT NULL,
            created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
        );
        """);

    await command.ExecuteNonQueryAsync();
}

// Health endpoint
app.MapGet("/health", () =>
    Results.Ok(new { status = "healthy" })
);

// Get all tasks
app.MapGet("/tasks", async (NpgsqlDataSource db) =>
{
    var tasks = new List<object>();

    await using var command = db.CreateCommand(
        "SELECT id, title FROM tasks ORDER BY id"
    );

    await using var reader = await command.ExecuteReaderAsync();

    while (await reader.ReadAsync())
    {
        tasks.Add(new
        {
            id = reader.GetInt32(0),
            title = reader.GetString(1)
        });
    }

    return Results.Ok(tasks);
});

// Create a task
app.MapPost("/tasks", async (
    CreateTaskRequest request,
    NpgsqlDataSource db) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
    {
        return Results.BadRequest(
            new { error = "Title is required." }
        );
    }

    await using var command = db.CreateCommand("""
        INSERT INTO tasks (title)
        VALUES ($1)
        RETURNING id, title;
        """);

    command.Parameters.AddWithValue(request.Title);

    await using var reader = await command.ExecuteReaderAsync();

    await reader.ReadAsync();

    var task = new
    {
        id = reader.GetInt32(0),
        title = reader.GetString(1)
    };

    return Results.Created($"/tasks/{task.id}", task);
});

app.Run();

record CreateTaskRequest(string Title);
