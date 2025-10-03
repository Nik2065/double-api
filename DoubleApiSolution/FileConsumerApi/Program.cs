using FileConsumerApi;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Добавляем SQLite и DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=./Data/commands.db"));

// Регистрируем очередь и фоновую службу
//builder.Services.AddSingleton<IDownloadQueue, InMemoryDownloadQueue>();
builder.Services.AddHostedService<FileDownloaderBackgroundService>();
builder.Services.AddHttpClient(); // для HttpClientFactory



var app = builder.Build();

// Автоматическое создание базы при запуске
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}


//
// Методы API
//

// GET: статус службы
app.MapGet("/", async (AppDbContext db) =>
{
    return Results.Ok("Сервис включен");
});



// GET: получение списка и статусов всех файлов
app.MapGet("/files", async (AppDbContext db) =>
{
    return await db.ConsumerFiles.ToListAsync();
});


app.MapGet("/key/{filename}/{command}", async (string filename, string command, AppDbContext db) =>
{
    var file = db.ConsumerFiles.Where(x => x.Filename == filename).FirstOrDefault();


    //файл + команда
    //1 файл уже есть 
    //if(file != null && command == file.LastCommand)
    //{
    //    //ничего не делаем
    //}
    if (file != null && command != file.LastCommand)
    {
        //меняем команду
        file.LastCommand = command;
        await db.SaveChangesAsync();
    }
    if (file == null)
    {
        //добавляем
        var f = new ConsumerFileDb
        {
            Filename = filename,
            LastCommand = command,
            State = ""
        };
    }


    //2 файла нет. добавляем


    return Results.Ok();
});

app.Run();