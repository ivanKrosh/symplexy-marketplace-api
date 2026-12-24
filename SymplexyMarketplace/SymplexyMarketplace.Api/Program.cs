using SymplexyMarketplace.Infrastructure;
using SymplexyMarketplace.Application.ContentSync.Commands;
using Serilog;
using SymplexyMarketplace.Application.Options;

Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    var dbConnectionString = builder.Configuration.GetConnectionString("SymplexyMarketplaceDb") ?? string.Empty;
    var googleCredPath = builder.Configuration.GetValue<string>("GoogleApis:CredentialsPath");

    builder.Services
        .AddDatabase(dbConnectionString)
        .AddDatabaseRepositories()
        .AddContentSynchronization();

    builder.Services
        .AddGoogleApisOptions(googleCredPath)
        .AddGoogleDriveAdapter();

    builder.Services.Configure<ApplicationOptions>(opts =>
    {
        opts.SourceSheetId = builder.Configuration.GetValue<string>("Application:SourceSheetId");
    });

    builder.Services.AddMediatR(cfg =>
    {
        cfg.RegisterServicesFromAssembly(typeof(SyncContentCommandHandler).Assembly);
    });

    builder.Services.AddControllers();
    builder.Services.AddSwaggerGen();

    builder.Host.UseSerilog((context, serviceProvider, loggerConfiguration) => loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(serviceProvider)
        .Enrich.FromLogContext());

    var app = builder.Build();
    
    app.UseSerilogRequestLogging();

// Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

//app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "An error occured while starting the application");
}
finally
{
    Log.CloseAndFlush();
}