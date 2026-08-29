/* ===========================================================================
 *  ____________/\\\____        ______/\\\_        __/\\\\\\\\\\\\\\\_
 *  __________/\\\\\____        __/\\\\\\\_        _\/////////////\\\_
 *   ________/\\\/\\\____        _\/////\\\_        ____________/\\\/__
 *    ______/\\\/\/\\\____        _____\/\\\_        __________/\\\/____
 *     ____/\\\/__\/\\\____        _____\/\\\_        ________/\\\/______
 *      __/\\\\\\\\\\\\\\\\_        _____\/\\\_        ______/\\\/________
 *       _\///////////\\\//__        _____\/\\\_        ____/\\\/__________
 *        ___________\/\\\____        _____\/\\\_        __/\\\/____________
 *         ___________\///_____        _____\///_         _\///______________
 * ===========================================================================
 *  Author   : James YinG
 *  Email    : james@taogame.com
 *  业务：软件开发 | 功能定制 | Bug修复 | 项目部署
 *  专业接单，品质保障，欢迎合作！
 * ===========================================================================
 */

using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using MinBok.Common;
using MinBok.Data;
using MinBok.Middleware;
using MinBok.Services;
using MinBok.Services.System;
using MinBok.Services.Biz;
using MinBok.Services.Tenant;
using MinBok.Services.Client;
using MinBok.Services.Notification;
using MinBok.BackgroundServices;

// DatabaseProvider extension
static string GetDatabaseProvider(WebApplicationBuilder builder)
{
    return builder.Configuration.GetValue<string>("DatabaseProvider") ?? "Sqlite";
}

static bool IsMySql(string provider) =>
    "MySql".Equals(provider, StringComparison.OrdinalIgnoreCase);

static void ConfigureDbContext(DbContextOptionsBuilder options, string provider, string connStr)
{
    if (IsMySql(provider))
        options.UseMySql(connStr, ServerVersion.AutoDetect(connStr));
    else
        options.UseSqlite(connStr);
}

var builder = WebApplication.CreateBuilder(args);

// Startup banner
var esc = "\x1b";
Console.WriteLine();
Console.WriteLine($@"{esc}[38;2;41;105;225m{esc}[1m____________/\\\____                ______/\\\_                __/\\\\\\\\\\\\\\\_        {esc}[0m");
Console.WriteLine($@"{esc}[38;2;52;122;235m{esc}[1m __________/\\\\\____                __/\\\\\\\_                _\/////////////\\\_       {esc}[0m");
Console.WriteLine($@"{esc}[38;2;70;140;240m{esc}[1m  ________/\\\/\\\____                _\/////\\\_                ____________/\\\/__      {esc}[0m");
Console.WriteLine($@"{esc}[38;2;100;110;235m{esc}[1m   ______/\\\/\/\\\____                _____\/\\\_                __________/\\\/____     {esc}[0m");
Console.WriteLine($@"{esc}[38;2;145;82;215m{esc}[1m    ____/\\\/__\/\\\____                _____\/\\\_                ________/\\\/______    {esc}[0m");
Console.WriteLine($@"{esc}[38;2;185;60;180m{esc}[1m     __/\\\\\\\\\\\\\\\\_                _____\/\\\_                ______/\\\/________   {esc}[0m");
Console.WriteLine($@"{esc}[38;2;215;50;140m{esc}[1m      _\///////////\\\//__                _____\/\\\_                ____/\\\/__________  {esc}[0m");
Console.WriteLine($@"{esc}[38;2;238;58;90m{esc}[1m       ___________\/\\\____                _____\/\\\_                __/\\\/____________ {esc}[0m");
Console.WriteLine($@"{esc}[38;2;245;105;50m{esc}[1m        ___________\///_____                _____\///_                 _\///______________{esc}[0m");
Console.WriteLine();
Console.WriteLine($@"  {esc}[38;2;130;140;150m{esc}[1m╔══════════════════════════════════════════════════════════════════════════╗{esc}[0m");
Console.WriteLine($@"  {esc}[38;2;130;140;150m{esc}[1m║{esc}[0m  {esc}[38;2;80;220;140m{esc}[1mAuthor   : James YinG{esc}[0m  {esc}[38;2;80;180;255m{esc}[1mEmail : james@taogame.com{esc}[0m  {esc}[38;2;255;200;60m{esc}[0m  {esc}[38;2;130;140;150m{esc}[1m                    ║{esc}[0m");
Console.WriteLine($@"  {esc}[38;2;130;140;150m{esc}[1m║{esc}[0m  {esc}[38;2;80;220;140m{esc}[1mGitHub   : github.com/JcSoftEar/minbok{esc}[0m{esc}[38;2;130;140;150m{esc}[1m                                    ║{esc}[0m");
Console.WriteLine($@"  {esc}[38;2;130;140;150m{esc}[1m║{esc}[0m  {esc}[38;2;255;200;60m{esc}[1m业务：软件开发 | 定制 | 修复 | 部署专业接单，品质保障，欢迎合作！{esc}[0m{esc}[38;2;130;140;150m{esc}[1m      ║{esc}[0m");
Console.WriteLine($@"  {esc}[38;2;130;140;150m{esc}[1m╚══════════════════════════════════════════════════════════════════════════╝{esc}[0m");
Console.WriteLine();

// Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console(
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {SourceContext}{NewLine}  {Message:lj}{NewLine}{Exception}"
    )
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Database
var dbProvider = GetDatabaseProvider(builder);
var dbConnStr = IsMySql(dbProvider)
    ? builder.Configuration.GetConnectionString("MySqlConnection")!
    : builder.Configuration.GetConnectionString("DefaultConnection")!;

Log.Information("Database Provider: {Provider}", dbProvider);

builder.Services.AddDbContext<AppDbContext>(options =>
    ConfigureDbContext(options, dbProvider, dbConnStr));

// JWT Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var jwtKey = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(jwtKey),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// Services
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<RoleService>();
builder.Services.AddScoped<PermissionService>();
builder.Services.AddScoped<LogService>();
builder.Services.AddScoped<ConfigService>();
builder.Services.AddScoped<PackageService>();
builder.Services.AddScoped<TenantService>();
builder.Services.AddScoped<TenantUserService>();
builder.Services.AddScoped<StoreService>();
builder.Services.AddScoped<TenantAuthService>();
builder.Services.AddScoped<ServiceCategoryService>();
builder.Services.AddScoped<ServiceItemService>();
builder.Services.AddScoped<StaffService>();
builder.Services.AddScoped<StoreResourceService>();
builder.Services.AddScoped<TenantRoleService>();
builder.Services.AddScoped<ScheduleService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<ReservationService>();
builder.Services.AddScoped<ClientAuthService>();
builder.Services.AddScoped<ClientBizService>();
builder.Services.AddScoped<ClientReservationService>();
builder.Services.AddScoped<TenantPermissionService>();
builder.Services.AddScoped<PackagePermissionService>();
builder.Services.AddScoped<TenantPermService>();
builder.Services.AddScoped<MemberLevelService>();
builder.Services.AddScoped<MemberTransactionService>();
builder.Services.AddScoped<MemberService>();
builder.Services.AddScoped<CardService>();
builder.Services.AddScoped<MemberConsumptionService>();
builder.Services.AddScoped<ScheduleManageService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<CouponService>();
builder.Services.AddScoped<ActivityService>();
builder.Services.AddScoped<PlatformDashboardService>();
builder.Services.AddScoped<TenantApprovalService>();
builder.Services.AddScoped<FeatureToggleService>();
builder.Services.AddScoped<QuotaHelper>();
builder.Services.AddScoped<MinBok.Services.Biz.AiUsageService>();
builder.Services.AddScoped<MinBok.AI.AiProviderFactory>();
builder.Services.AddSingleton<MinBok.AI.OpenAiProvider>();
builder.Services.AddHttpClient();
builder.Services.AddScoped<NotificationDispatcher>();
builder.Services.AddScoped<SiteNotificationService>();
builder.Services.AddScoped<INotificationSender, SmsSender>();
builder.Services.AddScoped<INotificationSender, EmailSender>();
builder.Services.AddScoped<DingTalkWebhookSender>();
builder.Services.AddScoped<OssService>();
builder.Services.Configure<MinBok.Services.Notification.NotificationSettings>(builder.Configuration.GetSection("Notification"));

// Infrastructure
builder.Services.AddSingleton(new SnowflakeIdGenerator(workerId: 1));
builder.Services.AddScoped<DataSeeder>();
builder.Services.AddScoped<TenantContext>();
builder.Services.AddSingleton(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    return new RedisService(config.GetValue<string>("Redis:Configuration") ?? "127.0.0.1:6379");
});

// Permission filter as scoped (since it depends on AuthService)
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<WechatNotifyService>();
builder.Services.AddHostedService<ReminderBackgroundService>();
builder.Services.AddScoped<PermissionAuthorizationFilter>();
builder.Services.AddScoped<PackagePermissionFilter>();
builder.Services.AddScoped<TenantPermissionFilter>();

// Controllers
builder.Services.AddControllers(options =>
{
    options.Filters.Add<PermissionAuthorizationFilter>();
    options.Filters.Add<PackagePermissionFilter>();
    options.Filters.Add<TenantPermissionFilter>();
}).AddJsonOptions(options =>
{
    // Serialize long as string to preserve Snowflake ID precision in JS
    options.JsonSerializerOptions.Converters.Add(new LongToStringJsonConverter());
});
builder.Services.AddEndpointsApiExplorer();

// Swagger
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "MinBok API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Migrate database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    // Fix missing columns in existing migration (20260721133109_AddTenantApproval)
    db.Database.ExecuteSqlRaw("ALTER TABLE biz_tenant ADD COLUMN IF NOT EXISTS ApprovalTime datetime(6) NULL");
    db.Database.ExecuteSqlRaw("ALTER TABLE biz_tenant ADD COLUMN IF NOT EXISTS ApproverId bigint NULL");
    // 预约端 H5 域名配置（用于生成扫码预约二维码）
    db.Database.ExecuteSqlRaw("ALTER TABLE biz_tenant ADD COLUMN IF NOT EXISTS BookingDomain varchar(255) NULL");

    // Seed data for existing databases (upsert, won't duplicate)
    var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
    await seeder.SeedAsync();
}

app.UseSerilogRequestLogging();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<TenantMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();
app.UseMiddleware<OperationLogMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
