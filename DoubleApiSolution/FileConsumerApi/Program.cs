using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ƒобавл€ем SQLite и DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=./Data/commands.db"));

var app = builder.Build();

// јвтоматическое создание базы при запуске
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

// GET: получение всех команд
/*app.MapGet("/commands", async (AppDbContext db) =>
{
    return await db.Commands.ToListAsync();
});*/

// GET: получение команды по ID
/*app.MapGet("/commands/{id}", async (int id, AppDbContext db) =>
{
    var command = await db.Commands.FindAsync(id);
    return command is null ? Results.NotFound() : Results.Ok(command);
});*/

// POST: добавление новой команды
/*app.MapPost("/commands", async (Command command, AppDbContext db) =>
{
    db.Commands.Add(command);
    await db.SaveChangesAsync();
    return Results.Created($"/commands/{command.Id}", command);
});*/

// PUT: обновление команды
/*app.MapPut("/commands/{id}", async (int id, Command updatedCommand, AppDbContext db) =>
{
    var command = await db.Commands.FindAsync(id);
    if (command is null) return Results.NotFound();

    command.Name = updatedCommand.Name;
    command.Description = updatedCommand.Description;
    await db.SaveChangesAsync();

    return Results.Ok(command);
});*/

// DELETE: удаление команды
/*app.MapDelete("/commands/{id}", async (int id, AppDbContext db) =>
{
    var command = await db.Commands.FindAsync(id);
    if (command is null) return Results.NotFound();

    db.Commands.Remove(command);
    await db.SaveChangesAsync();

    return Results.NoContent();
});*/

//-=-=-=-=-

// GET: статус службы
app.MapGet("/", async (AppDbContext db) =>
{
    return Results.Ok("—ервис включен");
});



// GET: получение всех файлов
app.MapGet("/files", async (AppDbContext db) =>
{
    return await db.ConsumerFiles.ToListAsync();
});


app.MapGet("/key/{filename}/{command}", async (string filename, string command, AppDbContext db) =>
{


    return Results.Ok();
});

app.Run();