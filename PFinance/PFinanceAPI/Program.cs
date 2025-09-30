using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.EntityFrameworkCore;
using PFinanceDLL.Context;
using PFinanceDLL.ServicesDAL;
var builder = WebApplication.CreateBuilder(args);

//Add connecitonString from the setting
var connString = builder.Configuration.GetConnectionString("Default");

builder.Services.AddDbContextFactory<PfinanceManagementContext>(option => option.UseSqlServer(connString));
//Add scopes to Injects the objects
builder.Services.AddScoped<IServiceAccount, ServiceAccount>();
builder.Services.AddScoped<IServiceBEntity, ServiceBEntity>();
builder.Services.AddScoped<IServiceCategory, ServiceCategory>();
builder.Services.AddScoped<IServiceCompany, ServiceCompany>();
builder.Services.AddScoped<IServiceInvoice, ServiceInvoice>();
builder.Services.AddScoped<IServiceTax, ServiceTax>();
//---------------------------------------------------------------------------------------------------------//

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme)
   .AddNegotiate();

builder.Services.AddAuthorization(options =>
{
    // By default, all incoming requests will be authorized according to the default policy.
    options.FallbackPolicy = options.DefaultPolicy;
});

//add  policy to work
builder.Services.AddCors(options =>
{
    options.AddPolicy("APIPolicy", app => { app.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod(); });
});

var app = builder.Build();

//Using the custome policy
app.UseCors("APIPolicy");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
