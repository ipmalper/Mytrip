using MyTrip.Application.Interfaces.Repositories;
using MyTrip.Application.UseCases.ScheduleTrip;
using MyTrip.Infrastructure.Repositories;
using MyTrip.Infrastructure.Persistence;
using MyTrip.Application.UseCases.ConfirmPickup;
using MyTrip.API.Middleware;
using MyTrip.Application.Common.Interfaces;
using MyTrip.Infrastructure.Services;
using MyTrip.Infrastructure.Settings;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using MyTrip.Application.UseCases.Auth;
using MyTrip.Application.Common.Authorization;
using Microsoft.AspNetCore.Authorization;
var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddSingleton<DapperContext>();
builder.Services.AddScoped<ITripRepository, TripRepository>();
builder.Services.AddScoped<IChildRepository, ChildRepository>();
builder.Services.AddScoped<IDriverRepository, DriverRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IJwtProvider, JwtProvider>();


builder.Services.AddScoped<LoginHandler>();
builder.Services.AddScoped<ScheduleTripHandler>();
builder.Services.AddTransient<ConfirmPickupHandler>();
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
// Auth config
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]))
        };
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(TripAuthorizationPolicy.MustOwnTrip, policy =>
        policy.Requirements.Add(new MustOwnTripRequirement()));
});
// Registrar el handler de autorización
builder.Services.AddScoped<IAuthorizationHandler, MustOwnTripHandler>();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpContextAccessor();
var app = builder.Build();

app.UseExceptionHandler(appError =>
{
    appError.Run(async context =>
    {
        var exception = context.Features
            .Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()
            ?.Error;

        if (exception is FluentValidation.ValidationException validationException)
        {
            context.Response.StatusCode = 400;
            context.Response.ContentType = "application/json";

            var errors = validationException.Errors
                .Select(e => new
                {
                    Field = e.PropertyName,
                    Error = e.ErrorMessage
                });

            await context.Response.WriteAsJsonAsync(new
            {
                Message = "Validation failed",
                Errors = errors
            });
        }
    });
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<GlobalExceptionMiddleware>();
app.MapControllers();
app.UseAuthentication();
app.UseAuthorization();

app.Run();

