using BankAccounts.Infraestructure.Interfaces;
using BankAccounts.Infraestructure.Repository;
using BankAccounts.Services.Interfaces;
using BankAccounts.Services.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IBankAccount, BankAccountService>();
builder.Services.AddScoped<IBankAccountRepository, BankAccountRepository>();

const string AllowAngularDev = "AllowAngularDev";
builder.Services.AddCors(options =>
{
    options.AddPolicy(AllowAngularDev, policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .SetIsOriginAllowed(_ => true)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowAnyMethod()
            .WithExposedHeaders("Content-Disposition");
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.UseSwagger();
app.UseSwaggerUI();

app.Run();
