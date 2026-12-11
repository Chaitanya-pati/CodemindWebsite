using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://0.0.0.0:5000");

builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient("Groq");
builder.Services.AddSingleton<Website.Services.ChatbotService>();
builder.Services.AddSingleton<Website.Services.ContactEmailSender>();
builder.Services.AddSingleton<Website.Services.EmailNotificationQueue>();
builder.Services.AddHostedService<Website.Services.EmailNotificationBackgroundService>();
builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("home-contact", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(10),
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.ContentType = "application/json";
        await context.HttpContext.Response.WriteAsJsonAsync(
            new { success = false, message = "Please wait a few minutes before sending another request." },
            cancellationToken);
    };
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();

app.UseStatusCodePagesWithReExecute("/Home/Error", "?code={0}");

// Canonical URLs: www to apex, and the duplicated home routes to "/".
app.Use(async (context, next) =>
{
    var host = context.Request.Host.Host;
    if (host.StartsWith("www.", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.Redirect(
            "https://codemindsoftware.com" + context.Request.Path + context.Request.QueryString,
            permanent: true);
        return;
    }

    var path = context.Request.Path.Value ?? "/";
    if (string.Equals(path, "/home", StringComparison.OrdinalIgnoreCase)
        || string.Equals(path, "/home/index", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.Redirect("/" + context.Request.QueryString, permanent: true);
        return;
    }

    await next();
});

app.UseRouting();

app.UseRateLimiter();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
