using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;
using WebApiGui.Data;
using WebApiGui.Mapping;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<WebApiGuiContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("WebApiGuiContext") ?? throw new InvalidOperationException("Connection string 'WebApiGuiContext' not found.")));

builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

builder.Services
    .AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        o.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "WebApiGui", Version = "v1" });
});

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
        builder =>
        {
            builder
                .SetIsOriginAllowed((host) => true) // Tillader enhver host
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials(); // Nødvendigt for SignalR
        });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "WebApiGui v1");
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
