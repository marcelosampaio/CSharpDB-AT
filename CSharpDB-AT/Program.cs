using CSharpDB_AT.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddScoped<DiscountService>();
builder.Services.AddScoped<LoggingService>();
builder.Services.AddScoped<ReservationService>();
builder.Services.AddScoped<CapacityMonitoringService>();
builder.Services.AddSingleton<PacoteTuristicoCatalogService>();
builder.Services.AddScoped<NoteService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/files"))
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }

    await next();
});

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

// teste de capacidade ultrapassada
//
using (var scope = app.Services.CreateScope())
{
    var capacityMonitoring = scope.ServiceProvider
        .GetRequiredService<CapacityMonitoringService>();

    capacityMonitoring.SimulateCapacity();
}

app.Run();