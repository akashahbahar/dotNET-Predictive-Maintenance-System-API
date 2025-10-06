using PredictiveMaintenanceAPI.Services;
using PredictiveMaintenanceSystem;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddLogging();

// Register HTTP Client for MLflow
builder.Services.AddHttpClient<MLflowService>();

// Register services - IMPORTANT: Register MLflowService BEFORE PredictionService
builder.Services.AddSingleton<MLflowService>();
builder.Services.AddSingleton<PredictionService>();
builder.Services.AddSingleton<NotificationService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins(
                "http://localhost:3000",   // React dev server
                "http://localhost:30002"   // Frontend exposed NodePort
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.UseCors("AllowReactApp");
app.MapControllers();

app.MapGet("/health", () => 
{
    return Results.Ok(new { 
        status = "Healthy", 
        timestamp = DateTime.UtcNow,
        service = "Predictive Maintenance API"
    });
});

app.MapGet("/", () => "Predictive Maintenance API is running!");

app.Run();