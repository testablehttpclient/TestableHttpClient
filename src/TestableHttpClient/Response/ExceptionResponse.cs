namespace TestableHttpClient.Response;

internal sealed class ExceptionResponse : IResponse
{
    public Task ExecuteAsync(HttpResponseContext context, CancellationToken cancellationToken)
    {
        return Task.FromException(new HttpRequestException());
    }
}
