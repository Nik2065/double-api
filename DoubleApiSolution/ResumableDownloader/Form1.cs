namespace ResumableDownloader
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnPause.Enabled = false;
        }

        private readonly HttpClient _httpClient = new();
        private CancellationTokenSource? _cts;
        private bool _isDownloading = false;


        private void bClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (_isDownloading)
            {
                MessageBox.Show("Загрузка уже запущена.");
                return;
            }

            var url = txtUrl.Text.Trim();
            var savePath = txtSavePath.Text.Trim();

            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(savePath))
            {
                MessageBox.Show("Введите URL и путь сохранения.");
                return;
            }

            _cts = new CancellationTokenSource();
            _isDownloading = true;
            btnStart.Enabled = false;
            btnPause.Enabled = true;

            try
            {
                await DownloadFileWithResumeAsync(url, savePath, _cts.Token);
                lblStatus.Text = "✅ Загрузка завершена!";
            }
            catch (OperationCanceledException)
            {
                lblStatus.Text = "⏸ Загрузка приостановлена.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"❌ Ошибка: {ex.Message}";
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isDownloading = false;
                btnStart.Enabled = true;
                btnPause.Enabled = false;
            }
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using var saveFileDialog = new SaveFileDialog();
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                txtSavePath.Text = saveFileDialog.FileName;
            }
        }

        private async Task DownloadFileWithResumeAsync(string url, string savePath, CancellationToken cancellationToken)
        {
            var tempPath = savePath + ".part";
            var fileInfo = new FileInfo(tempPath);
            long downloadedBytes = fileInfo.Exists ? fileInfo.Length : 0;

            // Получаем общий размер файла
            //using var headRequest = new HttpRequestMessage(HttpMethod.Head, url);
            //using var headResponse = await _httpClient.SendAsync(headRequest, cancellationToken);
            //if (!headResponse.IsSuccessStatusCode)
            //    throw new Exception($"Не удалось получить метаданные файла: {headResponse.StatusCode}");

            using var headRequest = new HttpRequestMessage(HttpMethod.Get, url);
            using var headResponse = await _httpClient.SendAsync(headRequest, HttpCompletionOption.ResponseHeadersRead, cancellationToken);


            var totalLength = headResponse.Content.Headers.ContentLength;
            if (!totalLength.HasValue)
                throw new Exception("Сервер не вернул размер файла.");

            long fileLength = totalLength.Value;

            lblStatus.Text = $"Файл: {fileLength} байт. Уже скачано: {downloadedBytes} байт.";

            // Если файл уже полностью скачан
            if (downloadedBytes >= fileLength)
            {
                if (File.Exists(tempPath))
                {
                    File.Move(tempPath, savePath, overwrite: true);
                }
                return;
            }

            // Открываем файл для дозаписи
            await using var fileStream = new FileStream(tempPath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
            fileStream.Seek(downloadedBytes, SeekOrigin.Begin);

            // Запрашиваем оставшуюся часть
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Range = new System.Net.Http.Headers.RangeHeaderValue(downloadedBytes, null);

            using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            if (response.StatusCode != System.Net.HttpStatusCode.PartialContent && downloadedBytes > 0)
                throw new Exception("Сервер не поддерживает дозагрузку (ожидался 206 Partial Content).");

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Ошибка сервера: {response.StatusCode}");

            var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);

            var buffer = new byte[64 * 1024]; // 64 КБ
            long totalRead = downloadedBytes;
            var progressStep = Math.Max(1, fileLength / 100);

            while (totalRead < fileLength)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var toRead = Math.Min(buffer.Length, fileLength - totalRead);
                var read = await contentStream.ReadAsync(buffer.AsMemory(0, (int)toRead), cancellationToken);
                if (read == 0) break;

                await fileStream.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
                await fileStream.FlushAsync(cancellationToken);

                totalRead += read;

                // Обновляем прогресс (раз в ~1%)
                if (totalRead % progressStep < read)
                {
                    var progress = (int)(totalRead * 100 / fileLength);
                    progressBar.Value = Math.Min(progress, 100);
                    lblStatus.Text = $"Скачано: {totalRead} / {fileLength} байт ({progress}%)";
                    Application.DoEvents(); // Обновить UI
                }
            }

            // Завершение: переименовать .part → оригинал
            fileStream.Close();
            if (totalRead >= fileLength)
            {
                File.Move(tempPath, savePath, overwrite: true);
            }
        }
    }
}
