using Microsoft.EntityFrameworkCore;
using yout.Context; // Namespace do seu AppDbContext

var builder = WebApplication.CreateBuilder(args);

// Configurar string de conexão
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Registrar AppDbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Adicionar serviços essenciais
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Middleware do Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// HTTPS redirection
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
