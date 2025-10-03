namespace FileConsumerApi
{
    public class FileDownloaderBackgroundService : BackgroundService
    {
        public FileDownloaderBackgroundService(
            AppDbContext db,
            ILogger<FileDownloaderBackgroundService> logger,
            IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClient = httpClientFactory.CreateClient();
        }

        private readonly ILogger<FileDownloaderBackgroundService> _logger;
        private readonly HttpClient _httpClient;


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {



            /*await foreach (var downloadTask in _queue.Reader.ReadAllAsync(stoppingToken))
            {
                try
                {
                    _logger.LogInformation("Начинаю загрузку файла: {Url}", downloadTask.FileUrl);

                    var response = await _httpClient.GetAsync(downloadTask.FileUrl, stoppingToken);
                    response.EnsureSuccessStatusCode();

                    using var stream = await response.Content.ReadAsStreamAsync(stoppingToken);
                    using var fileStream = new FileStream(downloadTask.SavePath, FileMode.Create, FileAccess.Write, FileShare.None);

                    await stream.CopyToAsync(fileStream, stoppingToken);

                    _logger.LogInformation("Файл успешно сохранён: {Path}", downloadTask.SavePath);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при загрузке файла {Url}", downloadTask.FileUrl);
                }
            }*/
        }
    }
}
