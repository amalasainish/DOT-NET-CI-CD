using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using TaxiBookingSystem.API.Authentication;
using TaxiBookingSystem.Infrastructure.Persistence;
using TaxiBookingSystem.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication("BasicAuthentication")
    .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("BasicAuthentication", null);

builder.Services.AddAuthorization();


builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddInfrastructure();

var app = builder.Build();

// Create database and tables on first run for local development/demo scenarios.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.EnsureCreated();

    // EnsureCreated does nothing if the database already contains tables.
    // This script guarantees the Rides table exists for local/dev runs.
    dbContext.Database.ExecuteSqlRaw(@"
IF OBJECT_ID(N'dbo.Rides', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Rides]
    (
        [Id] UNIQUEIDENTIFIER NOT NULL,
        [PickupLocation] NVARCHAR(4000) NOT NULL,
        [DropLocation] NVARCHAR(4000) NOT NULL,
        [Status] INT NOT NULL,
        [CreatedAt] DATETIME2 NOT NULL,
        [DriverId] UNIQUEIDENTIFIER NULL,
        CONSTRAINT [PK_Rides] PRIMARY KEY ([Id])
    );
END");
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
