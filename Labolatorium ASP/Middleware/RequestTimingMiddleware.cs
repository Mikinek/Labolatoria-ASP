// singleton – bezpieczny wielowątkowo licznik
namespace Labolatorium_ASP.Middleware;
using System.Diagnostics;

public class RequestStats                 
{
    private long _total;
    // odczyt stanu licznika
    public long Total => Interlocked.Read(ref _total);
    // inkrementacja licznika
    public long Hit() => Interlocked.Increment(ref _total);
}

public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _log;

    public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> log)
    { _next = next; _log = log; }

    public async Task InvokeAsync(HttpContext ctx, RequestStats stats)
    {
        var sw = Stopwatch.StartNew();
        var n = stats.Hit();
        // nagłówki z licznikiem i czasem dodajem tuż przed odesłaniem odpowiedzi
        ctx.Response.OnStarting(() =>                     {
            ctx.Response.Headers["X-Elapsed-Ms"] = sw.ElapsedMilliseconds.ToString();
            ctx.Response.Headers["X-Request-Count"] = n.ToString();
            return Task.CompletedTask;
        });
        // wywołanie następnej warstwy potoku
        await _next(ctx);                                 

        _log.LogInformation("{Method} {Path} -> {Status} w {Ms} ms", ctx.Request.Method,
            ctx.Request.Path, ctx.Response.StatusCode, sw.ElapsedMilliseconds);
    }
}