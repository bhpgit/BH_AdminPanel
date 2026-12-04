var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<BH_Admin.Options.BhpApiOptions>(
    builder.Configuration.GetSection(BH_Admin.Options.BhpApiOptions.SectionName));

builder.Services.AddHttpClient<BH_Admin.Services.IBhpApiService, BH_Admin.Services.BhpApiService>((sp, client) =>
{
    var opts = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<BH_Admin.Options.BhpApiOptions>>().Value;
    client.BaseAddress = new Uri(opts.BaseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(60);
});

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".BHAdmin.Session";
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Local LAN API is HTTP; keep HTTP profile usable without forced HTTPS redirect noise.
if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
