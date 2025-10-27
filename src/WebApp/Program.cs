using Azure.Identity;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Add services for Razor Pages
builder.Services.AddRazorPages();

// Create Redis config options with host information
var redisHost = builder.Configuration["Redis:Host"] ?? builder.Configuration["REDIS_HOST"] ?? "localhost:6379";
var redisConfigOptions = new ConfigurationOptions
{
    AbortOnConnectFail = false,
    EndPoints = { redisHost },
    Protocol = RedisProtocol.Resp3
};

// Configure Redis to authenticate with DefaultAzureCredential
await redisConfigOptions.ConfigureForAzureWithTokenCredentialAsync(new DefaultAzureCredential());

// Register singleton ConnectionMultiplexer
IConnectionMultiplexer connectionMultiplexer = ConnectionMultiplexer.Connect(redisConfigOptions);
builder.Services.AddSingleton(_ => connectionMultiplexer);

// Register Redis cache service
builder.Services.AddStackExchangeRedisCache(options =>
{
    // The registering of Redis as the IDistributed cache service must
    // set the ConnectionMultiplexerFactory (provided by the Microsoft.Azure.StackExchangeRedis
    // package) to use the existing singleton ConnectionMultiplexer.
    options.ConnectionMultiplexerFactory = () => Task.FromResult(connectionMultiplexer);
    options.InstanceName = "WebApp:";
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.Run();
