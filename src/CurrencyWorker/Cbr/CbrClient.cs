using System.Text;

namespace CurrencyWorker.Cbr;

public sealed class CbrClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CbrClient> _logger;

    public CbrClient(HttpClient httpClient, ILogger<CbrClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<string> GetXmlAsync(CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync(_httpClient.BaseAddress, cancellationToken);
        response.EnsureSuccessStatusCode();

        var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        var charset = response.Content.Headers.ContentType?.CharSet;

        var encoding = !string.IsNullOrWhiteSpace(charset)
            ? Encoding.GetEncoding(charset.Trim('"'))
            : Encoding.GetEncoding(1251);

        _logger.LogDebug(
            "CBR response received: {Bytes} bytes, encoding {Encoding}.",
            bytes.Length,
            encoding.WebName);

        return encoding.GetString(bytes);
    }
}
