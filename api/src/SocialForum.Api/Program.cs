using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SocialForum.Api.Domain.Models;
using SocialForum.Api.Features;
using SocialForum.Api.Features.Topics;
using SocialForum.Api.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthorization();
builder.Services
    .AddIdentity<User, IdentityRole>()
    .AddEntityFrameworkStores<ForumContext>();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
    
    options.User.RequireUniqueEmail = false;
    options.Stores.MaxLengthForKeys = 128;
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

var connectionString = builder.Configuration.GetConnectionString("SocialForum") ?? throw new Exception("SocialForum connection string not found");
builder.Services.AddDbContext<ForumContext>(options =>
    options.UseNpgsql(connectionString));

// Cors
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("Angular", policy =>
        {
            policy
                .WithOrigins(["http://localhost:4200", "http://172.17.0.2:4200"])
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
    });
}

var app = builder.Build();

app.MapSignInEndpoint();
app.MapRegisterEndpoint();
app.MapGet("/auth/me", async (HttpContext context, UserManager<User> mgr) =>
    {
        var user = await mgr.GetUserAsync(context.User);
        if (user == null)
            return Results.Unauthorized();

        return Results.Ok(new
        {
            user.Id,
            user.UserName,
        });
    })
    .WithName("GetMe")
    .AllowAnonymous();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapSwagger().RequireAuthorization();
}

app.UseCors("Angular");

app.UseAuthentication();
app.UseAuthorization();
app.MapTopicEndpoints();

app.Run();