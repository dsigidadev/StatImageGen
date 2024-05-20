using ErrorOr;

namespace StatImageGen.Api.Core;

public interface IHtmlToImageConverter
{
    public Task<ErrorOr<byte[]>> ConvertToPngBytesAsync(string html);
}