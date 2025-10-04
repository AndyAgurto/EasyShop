using System.Net.Http;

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
        Title = swaggerConfig["Title"] ?? "OrderService API",
        Version = swaggerConfig["Version"] ?? "v1",
        Description = swaggerConfig["Description"] ?? "API para gestión de órdenes de pedido."
    });
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

// Inyección de dependencias (Singleton para el repositorio de pedidos y Observer)
builder.Services.AddSingleton<Shared.IRepository<Shared.OrderDto>, OrderService.Repositories.InMemoryOrderRepository>();
// Observer compuesto
builder.Services.AddSingleton<OrderService.Observer.OrderNotifier>();
builder.Services.AddSingleton<OrderService.Observer.IOrderObserver>(sp =>
{
    var notifier = sp.GetRequiredService<OrderService.Observer.OrderNotifier>();
    // Registrar observadores concretos
    notifier.Subscribe(new OrderService.Observer.ConsoleOrderObserver());
    return notifier;
});

// Estrategias de descuento y resolver
builder.Services.AddSingleton<OrderService.Strategy.IDescuentoStrategy, OrderService.Strategy.DescuentoClienteRegularStrategy>();
builder.Services.AddSingleton<OrderService.Strategy.IDescuentoStrategy, OrderService.Strategy.DescuentoClienteVIPStrategy>();
builder.Services.AddSingleton<OrderService.Strategy.IDescuentoStrategyResolver, OrderService.Strategy.DefaultDescuentoStrategyResolver>();

// Idempotency store
builder.Services.AddSingleton<OrderService.Infrastructure.IIdempotencyStore, OrderService.Infrastructure.InMemoryIdempotencyStore>();

// HttpClient nombrado para InventoryService
var inventoryBaseUrl = builder.Configuration["Services:InventoryService:BaseUrl"] ?? "http://localhost:5106/";
builder.Services.AddHttpClient("InventoryService", client =>
{
    client.BaseAddress = new Uri(inventoryBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(10);
});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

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
        var problem = new { error = "Error interno en OrderService", detail = ex.Message };
        await context.Response.WriteAsJsonAsync(problem);
    }
});

app.UseCors();
app.UseHttpsRedirection();

// Seguridad básica (cabeceras). Para producción, ajustar CSP según recursos estáticos necesarios.
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["X-XSS-Protection"] = "0"; // Deshabilitado (deprecated) o usar sanitizer en front
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    context.Response.Headers["Permissions-Policy"] = "geolocation=(), microphone=(), camera=()";
    context.Response.Headers["Content-Security-Policy"] = "default-src 'none'; frame-ancestors 'none'; base-uri 'none'";
    await next();
});

app.MapControllers();

app.Run();
