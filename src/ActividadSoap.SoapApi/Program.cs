using System.ServiceModel.Channels;
using System.Text;
using ActividadSoap.SoapApi.Data;
using ActividadSoap.SoapApi.Services;
using Microsoft.EntityFrameworkCore;
using SoapCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSoapCore();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IProductoSoapService, ProductoSoapService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.UseRouting();
app.UseCors();

((IApplicationBuilder)app).UseSoapEndpoint<IProductoSoapService>(
    "/soap.svc",
    new SoapEncoderOptions
    {
        WriteEncoding = Encoding.UTF8,
        MessageVersion = MessageVersion.Soap11
    },
    SoapSerializer.XmlSerializer);

app.MapGet("/", () => "SOAP activo en /soap.svc");

app.Run();
