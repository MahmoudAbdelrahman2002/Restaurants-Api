using Restaurants.Mvc.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<Restaurants.Mvc.Filters.SyncRolesFilter>();
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<ISessionAuthService, SessionAuthService>();
builder.Services.AddScoped<Restaurants.Mvc.Filters.SyncRolesFilter>();
builder.Services.AddTransient<BearerTokenHandler>();

var apiBaseUrl = (builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7282").TrimEnd('/') + "/";
var isDevelopment = builder.Environment.IsDevelopment();

HttpMessageHandler CreateHandler()
{
    var handler = new HttpClientHandler();
    if (isDevelopment)
    {
        handler.ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
    }

    return handler;
}

void ConfigureClient(HttpClient client) => client.BaseAddress = new Uri(apiBaseUrl);

builder.Services.AddHttpClient("ApiRaw", ConfigureClient)
    .ConfigurePrimaryHttpMessageHandler(CreateHandler);

builder.Services.AddHttpClient<IAuthApiService, AuthApiService>(ConfigureClient)
    .ConfigurePrimaryHttpMessageHandler(CreateHandler);

builder.Services.AddHttpClient<IRestaurantsApiService, RestaurantsApiService>(ConfigureClient)
    .ConfigurePrimaryHttpMessageHandler(CreateHandler)
    .AddHttpMessageHandler<BearerTokenHandler>();

builder.Services.AddHttpClient<IDishesApiService, DishesApiService>(ConfigureClient)
    .ConfigurePrimaryHttpMessageHandler(CreateHandler)
    .AddHttpMessageHandler<BearerTokenHandler>();

builder.Services.AddHttpClient<ICategoriesApiService, CategoriesApiService>(ConfigureClient)
    .ConfigurePrimaryHttpMessageHandler(CreateHandler)
    .AddHttpMessageHandler<BearerTokenHandler>();

builder.Services.AddHttpClient<IIdentityApiService, IdentityApiService>(ConfigureClient)
    .ConfigurePrimaryHttpMessageHandler(CreateHandler)
    .AddHttpMessageHandler<BearerTokenHandler>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
