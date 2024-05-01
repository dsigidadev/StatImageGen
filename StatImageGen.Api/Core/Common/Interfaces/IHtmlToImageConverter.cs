using ErrorOr;

namespace StatImageGen.Api.Core;

public interface IHtmlToImageConverter
{
    public ErrorOr<byte[]> ConvertToPngBytes(string html);
}