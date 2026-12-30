using Nest;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Elasticsearch bağlantı yapılandırması (Elastic.Clients.Elasticsearch DI null getiriyor web üzerinden bağlanıyor burada null getiriyor araştırılacak) Nest kütüphanesi ile DI yapılabiliyor.
// Parola ve sertifika izi depoda durmaz; README'deki kurulum adımıyla verilir.
string ReadSetting(string name) => builder.Configuration[$"Elasticsearch:{name}"] is { Length: > 0 } value
    ? value
    : throw new InvalidOperationException($"Elasticsearch:{name} ayarı eksik. README dosyasındaki Kurulum bölümüne bakın.");

var settings = new ConnectionSettings(new Uri(ReadSetting("Url")))
    .CertificateFingerprint(ReadSetting("CertificateFingerprint"))
    .BasicAuthentication(ReadSetting("Username"), ReadSetting("Password"))
    .DefaultIndex("news");

var client = new ElasticClient(settings);

// Elasticsearch bağlantısı kontrol
var response = await client.PingAsync();
if (response.IsValid)
{
    Console.WriteLine("Elasticsearch'e başarıyla bağlanıldı.");
}
else
{
    Console.WriteLine("Elasticsearch bağlantısı başarısız.");
    Console.WriteLine($"Hata: {response.DebugInformation}");
}

//DI
builder.Services.AddSingleton<IElasticClient>(client);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

//Defatult route belirle
app.MapGet("/", async context =>
{
    context.Response.Redirect("/Scraping/Get");
});

app.MapControllers();

app.Run();
