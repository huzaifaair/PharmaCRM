using CRM_V5_API.App_Start;
using CRM_V5_API.Models.Security;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Cors;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StackExchange.Redis;
using Newtonsoft.Json.Serialization;
using Prometheus;
using System.Diagnostics;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using CRM_V5_API.Service;
using System.Configuration;
using Microsoft.OpenApi.Models;
using Serilog;
using CRM_V5_API.ExceptionHandler;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using CRM_V5_API.NotificationService;
using Microsoft.Extensions.FileProviders;
using Coravel;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL;

using Npgsql;
using CRM_V5_API.NewDB.Seeder_Functions.ISeeder;
using Newtonsoft.Json;
using CRM_V5_API.Controllers.NewDb.Mppaer;
using CRM_V5_API.NewDB.Repositories.IRepos;
using System.Text.Json;
using CRM_V5_API.NewDB.Entities;
using CRM_V5_API.NewDB.Services;
using CRM_V5_API.NewDB.Repositories.Repos;
using CRM_V5_API.NewDB.Repositories;

var builder = WebApplication.CreateBuilder(args);

/// New Db Connection and Seeders

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetSection("ConnectionStrings:ConnectionString").Value));

//var connectionString = builder.Configuration.GetConnectionString("ConnectionString");

//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseNpgsql(connectionString));

builder.Services.AddAutoMapper(typeof(Mapper));


// Register Seeders
builder.Services.AddTransient<ISeeder, FormSeeder>();
builder.Services.AddTransient<ISeeder, FieldSeeder>();
//builder.Services.AddTransient<ISeeder, FormFieldSeeder>();
//builder.Services.AddTransient<ISeeder, FormSubmissionSeeder>();
//builder.Services.AddTransient<ISeeder, FormSubmissionDataSeeder>();
builder.Services.AddTransient<DatabaseSeeder>();
var logPath = Path.Combine(AppContext.BaseDirectory, builder.Configuration.GetSection("CorsSettings:LogPath").Value);
if (string.IsNullOrEmpty(logPath))
{
    throw new ArgumentNullException("CorsSettings:LogPath", "Log path cannot be null or empty.");
}

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.File(
        path: logPath,
        rollingInterval: RollingInterval.Day
     )
    .CreateLogger();

builder.Host.UseSerilog();


builder.Logging.ClearProviders();
builder.Logging.AddSerilog();


var corsSettings = builder.Configuration.GetSection("CorsSettings");
var allowedOrigins = corsSettings.GetSection("AllowedOrigins").Get<string[]>();

string redisConnectionString = builder.Configuration.GetConnectionString("RedisConnectionString");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

builder.Services.AddHttpContextAccessor();
builder.Services.Configure<Jwt>(builder.Configuration.GetSection("Jwt"));

// Configure Redis
builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
{
    return ConnectionMultiplexer.Connect(redisConnectionString);
});

// Add Antiforgery
builder.Services.AddAntiforgery();
//builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

// Use global registration for the filter
builder.Services.AddScoped<ValidateAntiForgeryTokenFilter>();

builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddScoped<SessionHelper>();

builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        //options.JsonSerializerOptions.PropertyNameCaseInsensitive = false;
        //options.JsonSerializerOptions.PropertyNamingPolicy = null;
        options.SerializerSettings.ContractResolver = new DefaultContractResolver
        {
            NamingStrategy = new SnakeCaseNamingStrategy()
        };
        options.SerializerSettings.Formatting = Formatting.Indented; // Optional for pretty printing
        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
    });

// Add CORS services
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigin",
        builder => builder
            .WithOrigins(allowedOrigins) // Ensure allowedOrigins is correctly loaded
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c => {
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "JWTToken_Auth_API",
        Version = "v1"
    });

    // Define the security scheme
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 1safsfsdfdfd\"",
    });

    // Define the security requirement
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
            new string[] {}
        }
    });
});

// Add services to the container.
builder.Services.AddControllers();

//Add services to the container for coravel
builder.Services.AddHttpClient();
builder.Services.AddScoped<CronJobCheckAndSkipRequestTask>();
builder.Services.AddScoped<CronJobDasVerficationSummaryTask>();
builder.Services.AddScoped<CronJobSendPORInstallmentTask>();
builder.Services.AddScoped<CronJobNotifyUnderperformingDASTask>();

// Services
builder.Services.AddScoped<FormService>();
builder.Services.AddScoped<FormSubmissionService>();
builder.Services.AddScoped<FieldService>();
builder.Services.AddScoped<QualificationService>();
builder.Services.AddScoped<ClassificationService>();
builder.Services.AddScoped<DesignationService>();
builder.Services.AddScoped<SpecialityService>();
builder.Services.AddScoped<DoctorLocationService>();
builder.Services.AddScoped<DoctorService>();





// Services
builder.Services.AddScoped<IDesignationRepository, DesignationRepository>();
builder.Services.AddScoped<IFormRepository,FormRepository>();
builder.Services.AddScoped<IFieldRepository, FieldRepository>();
builder.Services.AddScoped<IFormSubmissionRepository, FormSubmissionRepository>();
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
builder.Services.AddScoped<IQualificationRepository, QualificationRepository>();
builder.Services.AddScoped<IClassificationRepository, ClassificationRepository>();
builder.Services.AddScoped<ISpecialityRepository, SpecialityRepository>();
builder.Services.AddScoped<IDoctorLocationRepository, DoctorLocationRepository>();








builder.Services.AddScheduler();


builder.Services.AddSingleton<NotificationsServices>();

// Initialize the Firebase Admin SDK
FirebaseApp.Create(new AppOptions()
{
    Credential = GoogleCredential.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "serviceAccountKey.json")),
});


var app = builder.Build();

// Run Seeders
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var databaseSeeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await databaseSeeder.SeedAllAsync(dbContext);
}



// Configuring SeriLog for logging 

// Correctly configure the log path

// Read CORS settings from configuration

//var app = builder.Build();

var swaggerEndpoint = builder.Configuration.GetSection("Swagger:Endpoint").Value;
var apiName = builder.Configuration.GetSection("Swagger:ApiName").Value;

swaggerEndpoint = swaggerEndpoint.Replace("{BaseUrl}", builder.Configuration["ApiSettings:BaseUrl"]);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint(swaggerEndpoint, apiName);
    });
}

// Configure the Coravel scheduler
app.Services.UseScheduler(scheduler =>
{
    scheduler
        .Schedule<CronJobNotifyUnderperformingDASTask>()
        .Daily(); // Schedule to run daily
});

app.Services.UseScheduler(scheduler =>
{
    scheduler
        .Schedule<CronJobCheckAndSkipRequestTask>()
        .Cron("0 */4 * * *"); // Every 4 hours at the start of the hour
});


app.Services.UseScheduler(scheduler =>
{
    scheduler
        .Schedule<CronJobDasVerficationSummaryTask>()
        .Cron("0 */6 * * *"); // Every 4 hours at the start of the hour
});

app.Services.UseScheduler(scheduler =>
{
    scheduler
        .Schedule<CronJobSendPORInstallmentTask>()
        .Daily(); // Schedule to run daily
});


// Use CORS middleware (before both UseAuthorization and UseHttpsRedirection)
app.UseCors("AllowSpecificOrigin");

// Expose Prometheus metrics endpoint
app.UseMetricServer();

app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();
app.UseGlobalExceptionHandlerMiddleware();


app.UseStaticFiles();

// Create histogram for measuring the duration of HTTP requests
var httpRequestDuration = Metrics.CreateHistogram(
    "http_request_duration_seconds",
    "Duration of HTTP requests in seconds",
    new HistogramConfiguration
    {
        Buckets = Histogram.LinearBuckets(start: 0.1, width: 0.2, count: 5),
    });

// Create counter for successful login requests
var loginCounter = Metrics.CreateCounter(
    "security_requests_total",
    "Total number of successful login requests");

// Gauge metric for monitoring process working set
var processWorkingSetGauge = Metrics.CreateGauge(
    "process_working_set_bytes",
    "Process working set in bytes");

// Summary metric for measuring GC collection count
var dotnetCollectionCountSummary = Metrics.CreateSummary(
    "dotnet_collection_count_summary",
    "GC collection count summary",
    new SummaryConfiguration
    {
        LabelNames = new[] { "generation" },
    });

// Standard metrics for monitoring process CPU usage
var processCpuUsage = Metrics.CreateGauge(
    "process_cpu_usage",
    "Total user and system CPU time spent in seconds");

// Standard metric for monitoring process start time
var processStartTime = Metrics.CreateGauge(
    "process_start_time_seconds",
    "Start time of the process since unix epoch in seconds");

// Standard metric for monitoring total number of threads
var processNumThreads = Metrics.CreateGauge(
    "process_num_threads",
    "Total number of threads");

// Standard metric for monitoring virtual memory size
var processVirtualMemory = Metrics.CreateGauge(
    "process_virtual_memory_bytes",
    "Virtual memory size in bytes");

// Standard metric for monitoring total allocated memory in .NET
var dotnetTotalMemory = Metrics.CreateGauge(
    "dotnet_total_memory_bytes",
    "Total known allocated memory");

app.Use(async (context, next) =>
{
    var startTime = Stopwatch.GetTimestamp();

    try
    {
        await next();
    }
    finally
    {
        var endTime = Stopwatch.GetTimestamp();
        var elapsedSeconds = (endTime - startTime) / (double)Stopwatch.Frequency;

        // Observe the duration of the HTTP request
        httpRequestDuration.Observe(elapsedSeconds);

        // Increment the counter for all successful requests
        if (context.Response.StatusCode == 200)
        {
            loginCounter.Inc();
        }

        // Update the gauge for process working set
        processWorkingSetGauge.Set(Process.GetCurrentProcess().WorkingSet64);

        // Update the summary for GC collection count
        var collectionCount = GC.CollectionCount(0);
        dotnetCollectionCountSummary.WithLabels("gen_0").Observe(collectionCount);

        collectionCount = GC.CollectionCount(1);
        dotnetCollectionCountSummary.WithLabels("gen_1").Observe(collectionCount);

        collectionCount = GC.CollectionCount(2);
        dotnetCollectionCountSummary.WithLabels("gen_2").Observe(collectionCount);

        // Update standard metrics
        processCpuUsage.Set(Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds);
        processStartTime.Set((long)(Process.GetCurrentProcess().StartTime.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds);
        processNumThreads.Set(Process.GetCurrentProcess().Threads.Count);
        processVirtualMemory.Set(Process.GetCurrentProcess().VirtualMemorySize64);
        dotnetTotalMemory.Set(GC.GetTotalMemory(false));

        // Log request duration and status code
        var loggerFactory = context.RequestServices.GetService<ILoggerFactory>();
        var requestLogger = loggerFactory.CreateLogger("RequestMetrics");
        requestLogger.LogInformation($"Request to {context.Request.Path} took {elapsedSeconds} seconds and returned status code {context.Response.StatusCode}");
    }
});

app.MapControllers();

app.Run();
