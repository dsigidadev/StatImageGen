using System.Drawing;
using System.Runtime.InteropServices;
using ErrorOr;
using GrapeCity.Documents.Html;

namespace StatImageGen.Api.Core.Services;

public class HtmlToImageConverter : IHtmlToImageConverter
{
    //private readonly string PathToChrome = Path.Combine(Path.GetTempPath(), ".gc-chromium");

    private const int ImageWidth = 420;
    private const int ImageHeight = 145;
    
    public ErrorOr<byte[]> ConvertToPngBytes(string html)
    {
        try
        {
            //var browserFetcher = new BrowserFetcher() { DestinationFolder = PathToChrome };
            var browserPath = BrowserFetcher.GetSystemChromePath();
            using var browser = GetBrowser(browserPath);
            using var pg = browser.NewPage(html, new PageOptions
            {
                WindowSize = new Size(ImageWidth, ImageHeight),
                DefaultBackgroundColor = Color.Transparent
            });

            return pg.ToPngBytes(); ;
        }
        catch (Exception ex)
        {
            return Error.Failure(ex.Message);
        }
    }

    private GcHtmlBrowser GetBrowser(string path)
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            return new GcHtmlBrowser(path, new LaunchOptions { RunWithNoSandbox = true });

        return new GcHtmlBrowser(path);
    }
}