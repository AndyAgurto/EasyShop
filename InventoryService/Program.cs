var builder = WebApplication.CreateBuilder(args);

// Configuración de CORS desde appsettings.json
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(allowedOrigins ?? new string[0])
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Servicios principales
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var swaggerConfig = builder.Configuration.GetSection("Swagger");
    options.SwaggerDoc(swaggerConfig["Version"] ?? "v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = swaggerConfig["Title"] ?? "InventoryService API",
        Version = swaggerConfig["Version"] ?? "v1",
        Description = swaggerConfig["Description"] ?? "API para gestión de inventario de productos."
    });
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

// Inyección de dependencias (Singleton para el repositorio de productos)
builder.Services.AddSingleton<Shared.IRepository<Shared.ProductoDto>, InventoryService.Repositories.InMemoryProductRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware global de manejo de errores simple
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";
        var problem = new { error = "Error interno en InventoryService", detail = ex.Message };
        await context.Response.WriteAsJsonAsync(problem);
    }
});

app.UseCors();
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
