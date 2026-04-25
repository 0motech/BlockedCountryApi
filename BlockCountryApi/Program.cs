using BlockedCountriesApi.Services;
using BlockedCountryApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddSingleton<IBlockedCountryService, BlockedCountryService>(); 

builder.Services.AddHttpClient<IIpGeolocationService, IpGeolocationService>();

builder.Services.AddHostedService<TemporalBlockCleanupService>();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();