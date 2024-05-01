using ErrorOr;

namespace StatImageGen.Api.Core;

public interface IExternalImageStorage
{
    Task<ErrorOr<string>> UploadAsync(string path);
    Task<ErrorOr<string>> UploadAsync(byte[] bytes, string fileName);
}