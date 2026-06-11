using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using OpenProject.Cli.Core.Configuration;
using OpenProject.Cli.Core.Models;

namespace OpenProject.Cli.Core.Api;

public sealed class OpenProjectClient : IOpenProjectClient
{
    private readonly HttpClient _httpClient;
    private readonly OpenProjectOptions _options;

    public OpenProjectClient(HttpClient httpClient, IOptions<OpenProjectOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<T> GetAsync<T>(string path, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Get, path, content: null, cancellationToken);
        return await ReadSuccessAsync<T>(response, cancellationToken);
    }

    public async Task<TResponse> PostAsync<TRequest, TResponse>(
        string path,
        TRequest body,
        CancellationToken cancellationToken = default)
    {
        using var content = CreateJsonContent(body);
        using var response = await SendAsync(HttpMethod.Post, path, content, cancellationToken);
        return await ReadSuccessAsync<TResponse>(response, cancellationToken);
    }

    public async Task<TResponse> PatchAsync<TRequest, TResponse>(
        string path,
        TRequest body,
        CancellationToken cancellationToken = default)
    {
        using var content = CreateJsonContent(body);
        using var request = CreateRequest(HttpMethod.Patch, path, content);
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        return await ReadSuccessAsync<TResponse>(response, cancellationToken);
    }

    public async Task DeleteAsync(string path, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Delete, path, content: null, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        string path,
        HttpContent? content,
        CancellationToken cancellationToken)
    {
        using var request = CreateRequest(method, path, content);
        return await _httpClient.SendAsync(request, cancellationToken);
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string path, HttpContent? content)
    {
        _options.Validate();

        var request = new HttpRequestMessage(method, NormalizePath(path));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/hal+json"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);

        if (content is not null)
        {
            request.Content = content;
        }

        return request;
    }

    private static string NormalizePath(string path) =>
        path.StartsWith('/') ? path : $"/{path}";

    private static StringContent CreateJsonContent<T>(T body)
    {
        var json = JsonSerializer.Serialize(body, OpenProjectJson.SerializerOptions);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    private static async Task<T> ReadSuccessAsync<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        await EnsureSuccessAsync(response, cancellationToken);

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var result = await JsonSerializer.DeserializeAsync<T>(stream, OpenProjectJson.SerializerOptions, cancellationToken);

        if (result is null)
        {
            throw new OpenProjectApiException(
                response.StatusCode,
                "OpenProject returned an empty response body.");
        }

        return result;
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        ApiErrorResponse? error = null;
        var body = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(body))
        {
            try
            {
                error = JsonSerializer.Deserialize<ApiErrorResponse>(body, OpenProjectJson.SerializerOptions);
            }
            catch (JsonException)
            {
                // Keep raw body in the exception message below.
            }
        }

        var message = error?.Message
            ?? (string.IsNullOrWhiteSpace(body) ? response.ReasonPhrase : body)
            ?? $"Request failed with status {(int)response.StatusCode}.";

        throw new OpenProjectApiException(response.StatusCode, message, error);
    }
}
