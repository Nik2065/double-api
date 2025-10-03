using Microsoft.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

// Добавляем appsettings.json (автоматически подключается, но убедимся)
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

var app = builder.Build();

// Получаем путь из конфигурации
var config = app.Configuration;
var fileStoragePath = config["FileStorage:Path"] ?? "Files";

// Преобразуем относительный путь в абсолютный (если нужно)
var webHostEnv = app.Services.GetRequiredService<IWebHostEnvironment>();
var absoluteFileStoragePath = Path.IsPathFullyQualified(fileStoragePath)
    ? fileStoragePath
    : Path.Combine(webHostEnv.ContentRootPath, fileStoragePath);

// Убедимся, что папка существует (опционально)
if (!Directory.Exists(absoluteFileStoragePath))
{
    throw new DirectoryNotFoundException($"Папка хранения файлов не найдена: {absoluteFileStoragePath}");
}

app.MapGet("/download/{fileName}", async (string fileName, HttpContext context) =>
{
    // Защита от path traversal (важно!)
    if (string.IsNullOrEmpty(fileName) || fileName.Contains("..") || fileName.Contains(":"))
        return Results.BadRequest("Некорректное имя файла.");

    var filePath = Path.Combine(absoluteFileStoragePath, fileName);

    // Проверка, что файл находится внутри разрешённой директории
    if (!filePath.StartsWith(absoluteFileStoragePath, StringComparison.OrdinalIgnoreCase))
        return Results.Forbid();

    if (!File.Exists(filePath))
        return Results.NotFound();

    var fi = new FileInfo(filePath);
    var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 65536, useAsync: true);

    return Results.Stream(
        stream,
        contentType: "application/octet-stream",
        fileDownloadName: fileName,
        lastModified: fi.LastWriteTimeUtc,
        entityTag: new EntityTagHeaderValue($"\"{fi.Length:X}\""),
        enableRangeProcessing: true
    );
});

app.Run();