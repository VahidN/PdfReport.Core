using Microsoft.AspNetCore.Mvc;
using PdfRpt.Core.SampleWebApp.Reports;

namespace PdfRpt.Core.SampleWebApp.Controllers;

public class HomeController : Controller
{
    // only 1 thread can access the code
    private static readonly SemaphoreSlim _semaphoreSlim = new(initialCount: 1, maxCount: 1);
    private readonly IWebHostEnvironment _hostingEnvironment;

    public HomeController(IWebHostEnvironment hostingEnvironment) => _hostingEnvironment = hostingEnvironment;

    public async Task<IActionResult> Index()
        => await RunThrottledAsync(() =>
        {
            var reportBytes = InMemoryPdfReport.CreateInMemoryPdfReport(_hostingEnvironment.WebRootPath);

            return File(reportBytes, contentType: "application/pdf", fileDownloadName: "report.pdf");
        });

    /// <summary>
    ///     GET /home/streaming
    /// </summary>
    public async Task<IActionResult> Streaming()
        => await RunThrottledAsync(() =>
        {
            using var outputStream = new MemoryStream();
            InMemoryPdfReport.CreateStreamingPdfReport(_hostingEnvironment.WebRootPath, outputStream);

            return new FileStreamResult(outputStream, contentType: "application/pdf")
            {
                EnableRangeProcessing = true,
                FileDownloadName = "report.pdf"
            };
        });

    public async Task<T> RunThrottledAsync<T>(Func<T> action)
    {
        if (action is null)
        {
            throw new ArgumentNullException(nameof(action));
        }

        await _semaphoreSlim.WaitAsync();

        try
        {
            return action();
        }
        finally
        {
            _semaphoreSlim.Release();
        }
    }
}
