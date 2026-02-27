using ALMS.Core;
using ALMS.Core.Interfaces;
using ALMS.Core.Interfaces.IUnitOfWork;
using ALMS.Core.Models;
using ALMS.Infrastructure.DbContexts;
using ALMS.Infrastructure.DbInitializer;
using ALMS.Infrastructure.Helper;
using ALMS.Infrastructure.Notification;
using ALMS.Infrastructure.Repository;
using ALMS.Infrastructure.ServiceExtension;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
//using Rotativa;
//using Rotativa.AspNetCore;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//   options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ALMSComDB")));

// Add the factory so we can safely create new DbContexts
//builder.Services.AddPooledDbContextFactory<ApplicationDbContext>(options =>
//    options.UseNpgsql(builder.Configuration.GetConnectionString("ALMSComDB")));

//builder.Services.Configure<StripeSettings>(builder.Configuration.GetSection("Stripe"));

builder.Services.AddIdentity<ApplicationUser, ApplicationRole>().AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(options => {
    options.LoginPath = $"/Account/Login";
    options.LogoutPath = $"/Account/Logout";
    options.AccessDeniedPath = $"/Account/AccessDenied";
});
builder.Services.AddAuthentication().AddFacebook(option => {
    option.AppId = "193813826680436";
    option.AppSecret = "8fc42ae3f4f2a4986143461d4e2da919";
});
builder.Services.AddAuthentication().AddMicrosoftAccount(option => {
    option.ClientId = "ec4d380d-d631-465d-b473-1e26ee706331";
    option.ClientSecret = "qMW8Q~LlEEZST~SDxDgcEVx_45LJQF2cQ_rEKcSQ";
});

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(100);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
builder.Services.AddScoped<IDbInitializer, DbInitializer>();

builder.Services.AddRazorPages();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
 builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddScoped<IEmailTemplateService, EmailTemplateService>();

// ?? Add the WebOptimizer Bundles via extension method
builder.Services.AddWebOptimizerBundles();
builder.Services.AddHttpContextAccessor();


var app = builder.Build();


// ? List of supported cultures
var supportedCultures = new[]
{
    new CultureInfo("en-US"), // US
    new CultureInfo("en-GB"), // UK
    new CultureInfo("fr-FR"), // France
    new CultureInfo("ja-JP")  // Japan
};

// ? Configure localization
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en-GB"), // Fallback
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};

// ? Detect culture from browser settings
localizationOptions.RequestCultureProviders.Insert(0, new AcceptLanguageHeaderRequestCultureProvider());

app.UseRequestLocalization(localizationOptions);

// Configure the service activator
ServiceActivator.Configure(app.Services);
DbContextHelper.Configure(app.Services);
// ? Option 1 (Recommended)
var loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();
var logger = loggerFactory.CreateLogger("PageHelper");

PageHelper.Configure(
    app.Services,
    logger,
    app.Services.GetRequiredService<IWebHostEnvironment>()
);

UserHelper.Configure(app.Services.GetRequiredService<IHttpContextAccessor>());

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseWebOptimizer();
app.UseStaticFiles();
//StripeConfiguration.ApiKey = builder.Configuration.GetSection("Stripe:SecretKey").Get<string>();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();
await SeedDatabase();

// ? Rotativa setup (moved here for .NET 8)
//RotativaConfiguration.Setup(app.Environment.WebRootPath, "Rotativa");
app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
     pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();


async Task SeedDatabase()
{
    using (var scope = app.Services.CreateScope())
    {
        var dbInitializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
        await dbInitializer.InitializeAsync();
       // var updater = new CreatedByUpdater(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
       // await updater.UpdateCreatedByAsync();
    }
}