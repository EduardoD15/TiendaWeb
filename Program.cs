using Supabase;
using MiApi.Configuration;
using MiApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Configurar Supabase Settings
var supabaseSettings = builder.Configuration
    .GetSection("Supabase")
    .Get<SupabaseSettings>();

if (supabaseSettings == null || 
    string.IsNullOrEmpty(supabaseSettings.Url) || 
    string.IsNullOrEmpty(supabaseSettings.Key))
{
    throw new InvalidOperationException(
        "La configuración de Supabase no está completa en appsettings.json");
}

// Registrar Supabase Client como Singleton
builder.Services.AddSingleton(provider =>
{
    var options = new SupabaseOptions
    {
        AutoConnectRealtime = false // No necesitamos realtime para este ejemplo
    };

    var client = new Client(
        supabaseSettings.Url,
        supabaseSettings.Key,
        options);

    // Inicializar el cliente
    client.InitializeAsync().Wait();

    return client;
});

// Registrar servicios
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IRegistroService, RegistroService>();

// Agregar servicios al contenedor
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurar CORS (opcional, útil para desarrollo)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configurar el pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();