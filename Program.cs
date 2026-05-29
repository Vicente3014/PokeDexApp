using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PokeDexApp.Data;
using PokeDexApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Base de dados
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
           .EnableSensitiveDataLogging()
           .LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Error));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Identity (login/registo)
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

// HttpClient para a PokéAPI
builder.Services.AddHttpClient("PokeAPI", client =>
{
    client.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
});

// Serviços da aplicação (vamos criar a seguir)
builder.Services.AddScoped<PokemonService>();
builder.Services.AddScoped<TeamService>();
builder.Services.AddScoped<BattleService>();
builder.Services.AddScoped<TeamBattleService>();
builder.Services.AddScoped<FavoriteService>();

builder.Services.AddMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

//app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();