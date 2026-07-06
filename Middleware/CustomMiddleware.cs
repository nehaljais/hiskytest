
namespace practice.Middleware
{
    public class CustomMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            await context.Response.WriteAsync("My custom middleware starts");
            string example = "Hello, Middleware!";
            example.mycustomextensio();
            await next(context);
        }
    }
}
