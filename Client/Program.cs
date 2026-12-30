using Nest;

var builder = WebApplication.CreateBuilder(args);


// Parola ve sertifika izi depoda durmaz; README'deki kurulum adımıyla verilir.
string ReadSetting(string name) => builder.Configuration[$"Elasticsearch:{name}"] is { Length: > 0 } value
    ? value
    : throw new InvalidOperationException($"Elasticsearch:{name} ayarı eksik. README dosyasındaki Kurulum bölümüne bakın.");

var settings = new ConnectionSettings(new Uri(ReadSetting("Url")))
    .CertificateFingerprint(ReadSetting("CertificateFingerprint"))
    .BasicAuthentication(ReadSetting("Username"), ReadSetting("Password"))
    .DefaultIndex("news");
var client = new ElasticClient(settings);


// Add services to the container.
builder.Services.AddControllersWithViews();

//DI
builder.Services.AddSingleton<IElasticClient>(client);


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
