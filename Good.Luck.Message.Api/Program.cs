using Good.Luck.Message.Domain;
using Good.Luck.Message.Domain.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<SendMessages>().Bind(builder.Configuration.GetSection("Send_Message"));

builder.Services.AddTransient<IMessageBussines, MessageBussines>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        // ESTA RUTA ES LA CLAVE:
        options.SwaggerEndpoint("/openapi/v1.json", "Mi API V1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.Run();
