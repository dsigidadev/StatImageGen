using ErrorOr;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using StatImageGen.Api.Core.Common.Settings;

namespace StatImageGen.Api.Core.Services;

public class ExternalImageStorage : IExternalImageStorage
{
    private readonly HttpClient _httpClient;
    private ImageApiSettings _imageApiSettings;

    public ExternalImageStorage(
        HttpClient client, 
        IOptions<ImageApiSettings> imageApiOptions)
    {
        _httpClient = client;
        _imageApiSettings = imageApiOptions.Value;
    }
    
    public async Task<ErrorOr<string>> UploadAsync(string path)
    {
        string requestUrl = $"{_imageApiSettings.BaseUrl}/1/upload?key={_imageApiSettings.ApiKey}";
        var content = CreateDataContent(path);
        var response = await SendUploadPostAsync(requestUrl, content);

        return GetStringFromResponse(response);
    }

    public async Task<ErrorOr<string>> UploadAsync(byte[] bytes, string fileName)
    {
        string requestUrl = $"https://api.imgbb.com/1/upload?key={_imageApiSettings.ApiKey}";
        var content = CreateDataContent(bytes, fileName);
        var response = await SendUploadPostAsync(requestUrl, content);

        return GetStringFromResponse(response);
    }

    private async Task<string> SendUploadPostAsync(string requestUrl, MultipartFormDataContent content)
    {
        HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, requestUrl) { Content = content };
        HttpResponseMessage response = await _httpClient.SendAsync(request);
        return await response.Content.ReadAsStringAsync();
    }

    private MultipartFormDataContent CreateDataContent(string imagePath)
    {
        MultipartFormDataContent content = new MultipartFormDataContent();
        string base64OfImage = Convert.ToBase64String(File.ReadAllBytes(imagePath));
        content.Add(new StringContent(base64OfImage), "image");
        content.Add(new StringContent(Path.GetFileNameWithoutExtension(imagePath)), "name");
        return content;
    }

    private MultipartFormDataContent CreateDataContent(byte[] bytes, string fileName)
    {
        MultipartFormDataContent content = new MultipartFormDataContent();
        string base64OfImage = Convert.ToBase64String(bytes);
        content.Add(new StringContent(base64OfImage), "image");
        content.Add(new StringContent(Path.GetFileNameWithoutExtension(fileName)), "name");
        return content;
    }

    private ErrorOr<string> GetStringFromResponse(string response)
    {
        JObject jsonObject = JObject.Parse(response);
        var result = jsonObject.SelectToken("data.url").ToString();
        if (result is null) return Error.Failure($"Json parsing exception");
        return result;
    }
}