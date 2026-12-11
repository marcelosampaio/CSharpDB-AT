using CSharpDB_AT.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddScoped<DiscountService>();
builder.Services.AddScoped<LoggingService>();
builder.Services.AddScoped<ReservationService>();
builder.Services.AddScoped<CapacityMonitoringService>();
builder.Services.AddSingleton<PacoteTuristicoCatalogService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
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