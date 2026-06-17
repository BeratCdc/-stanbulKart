using BusinessLayer.Abstract;
using BusinessLayer.Concrete;
using BusinessLayer.Helpers;
using BusinessLayer.Jobs;
using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete;
using Hangfire;
using Hangfire.MemoryStorage;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.RateLimiting;
using PresentationLayer.BGJobs;
using System.Threading.RateLimiting;
log4net.Util.LogLog.InternalDebugging = true;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.AddLog4Net("log4net.config");

builder.Services.AddHttpClient();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "TEST";
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
        options.LoginPath = "/Account/Index";
        options.AccessDeniedPath = "/ErrorPage/AccessDenied";
    });
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("AddCardLimiter", opt =>
    {
        opt.Window = TimeSpan.FromMinutes(1);
        opt.PermitLimit = 3;
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 0;
    });
    options.AddFixedWindowLimiter("AuthLimiter", opt =>
    {
        opt.Window = TimeSpan.FromMinutes(1);
        opt.PermitLimit = 5;
        opt.QueueLimit = 0;
    });
    options.AddFixedWindowLimiter("ForgotPasswordLimiter", opt =>
    {
        opt.Window = TimeSpan.FromMinutes(3);
        opt.PermitLimit = 2;
        opt.QueueLimit = 0;
    });
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});
builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseMemoryStorage());
builder.Services.AddHangfireServer();
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<ICardDal, DapperCardRepository>();
builder.Services.AddScoped<IRoleDal, DapperRoleRepository>();
builder.Services.AddScoped<IUserDal, DapperUserRepository>();
builder.Services.AddScoped<ISavedCardDal, DapperSavedCardRepository>();
builder.Services.AddScoped<ICampaignDal, DapperCampaignRepository>();
builder.Services.AddScoped<ICardTransactionDal, DapperCardTransactionRepository>();
builder.Services.AddScoped<ICardApplicationDal,DapperCardApplicationRepository >();
builder.Services.AddScoped<INotificationDal, DapperNotificationRepository>();
builder.Services.AddScoped<ISubscriptionPackageDal,DapperSubscriptionPackageRepository>();
builder.Services.AddScoped<ICardSubscriptionDal,DapperCardSubscriptionRepository>();
builder.Services.AddScoped<IMenuDal, DapperMenuRepository>();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IMenuService, MenuManager>();
builder.Services.AddScoped<INotificationService, NotificationManager>();
builder.Services.AddScoped<ICardApplicationService, CardApplicationManager>();
builder.Services.AddScoped<BusinessLayer.ExternalServices.IyzicoPaymentService>();
builder.Services.AddScoped<IStatisticDal, DapperStatisticRepository>();
builder.Services.AddScoped<IUserService, UserManager>();
builder.Services.AddScoped<ISubscriptionPackageService, SubscriptionPackageManager>();
builder.Services.AddScoped<ICardSubscriptionService, CardSubscriptionManager>();
builder.Services.AddScoped<ICampaignService, CampaignManager>();
builder.Services.AddScoped<ICardTransactionService, CardTransactionManager>();
builder.Services.AddScoped<ISavedCardService, SavedCardManager>();
builder.Services.AddScoped<ICardService, CardManager>();
builder.Services.AddScoped<IRoleService, RoleManager>();
builder.Services.AddScoped<IStatisticService, StatisticManager>();
builder.Services.AddScoped<CurrencyService>();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddScoped<IEmailService, EmailManager>();
builder.Services.AddSignalR();
builder.Services.AddScoped<PresentationLayer.BGJobs.CargoJobManager>();
var app = builder.Build();
DataSecurityHelper.Initialize(builder.Configuration);
app.UseHangfireDashboard("/hangfire");
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseMiddleware<PresentationLayer.Middlewares.GlobalExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.Use(async (context, next) =>
{
    context.Response.Headers.Append("Cache-Control", "no-cache, no-store, must-revalidate");
    context.Response.Headers.Append("Pragma", "no-cache");
    context.Response.Headers.Append("Expires", "-1");
    await next();
});
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=AdminDashboard}/{action=Index}/{id?}"
);
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Index}/{id?}");
app.MapHub<PresentationLayer.Hubs.NotificationHub>("/notificationHub");

using (var scope = app.Services.CreateScope())
{
    var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();

    recurringJobManager.AddOrUpdate<DatabaseCleanupJob>(
        "card-cleaner-job",
        job => job.CleanSoftDeletedCards(),
        Cron.Minutely);

    recurringJobManager.AddOrUpdate<AutoBakiyeJob>(
    "otomatik-bakiye-yukleme-job",
    job => job.CheckAndLoadBalances(),
    Cron.Minutely);

    RecurringJob.AddOrUpdate<ICardSubscriptionService>(
    "abonman-temizleyici-job", 
    service => service.TDeactivateExpiredSubscriptions(),
    Cron.Minutely);
}
app.Run();
