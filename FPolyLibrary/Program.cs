using BusinessObjects.Models;
using FPolyLibrary.AutoMapper;
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.OData.ModelBuilder;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<Fa25Prn232Context>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<DataAccessObjects.DataAccessLayer.BookDAO>();
builder.Services.AddScoped<Repositories.Repositories.IBookRepository, Repositories.Repositories.BookRepository>();

builder.Services.AddScoped<DataAccessObjects.DataAccessLayer.BorrowingDAO>();
builder.Services.AddScoped<Repositories.Repositories.IBorrowingRepository, Repositories.Repositories.BorrowingRepository>();

builder.Services.AddScoped<DataAccessObjects.DataAccessLayer.UserDAO>();
builder.Services.AddScoped<Repositories.Repositories.IUserRepository, Repositories.Repositories.UserRepository>();


// Add Session support
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add services to the container.

// Configure OData Model
var modelBuilder = new ODataConventionModelBuilder();
modelBuilder.EntitySet<Book>("Books");

// Add services to the container.
builder.Services.AddControllers()
    .AddOData(options => options
        .Select()
        .Filter()
        .OrderBy()
        .Expand()
        .Count()
        .SetMaxTop(100)
        .AddRouteComponents(
            routePrefix: "odata",
            model: modelBuilder.GetEdmModel(),
            configureServices: services => services.AddRouting())
        .RouteOptions.EnableKeyAsSegment = false
    );// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<AutoMapperProfiles>());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseSession();

app.UseAuthorization();

app.MapControllers();

app.Run();
