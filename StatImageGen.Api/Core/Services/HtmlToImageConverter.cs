
using System.Runtime.InteropServices;
using ErrorOr;

using PuppeteerSharp;
using BrowserFetcher = PuppeteerSharp.BrowserFetcher;
using LaunchOptions = PuppeteerSharp.LaunchOptions;

namespace StatImageGen.Api.Core.Services;

public class HtmlToImageConverter : IHtmlToImageConverter
{
    //private readonly string PathToChrome = Path.Combine(Path.GetTempPath(), ".gc-chromium");

    private const int ImageWidth = 420;
    private const int ImageHeight = 145;
    
    public async Task<ErrorOr<byte[]>> ConvertToPngBytesAsync(string html)
    {
        try
        {
            await using var browser = await Puppeteer.LaunchAsync(new LaunchOptions
            {
                ExecutablePath = "/usr/bin/google-chrome",
                Headless = true,
                Args = new[] { "--no-sandbox" }
            });
            var page = await browser.NewPageAsync();
            await page.SetContentAsync(html);
            await page.SetViewportAsync(new ViewPortOptions
            {
                Width = ImageWidth,
                Height = ImageHeight
            });
            byte[] screenshotBytes = await page.ScreenshotDataAsync(new ScreenshotOptions
            {
                FullPage = true,
                OmitBackground = true
            });
            return screenshotBytes;
        }
        catch (Exception ex)
        {
            return Error.Failure(ex.Message);
        }
    }
}