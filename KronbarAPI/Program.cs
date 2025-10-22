using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Azure.Identity;
using KronbarAPI.Configurations;
using KronbarAPI.Data;
using KronbarAPI.Services;
using KronbarAPI.Services.Interface;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Adds the controllers
builder.Services.AddControllers().AddJsonOptions(options => 
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        
        options.JsonSerializerOptions.WriteIndented = true;
    }  
);

builder.Services.AddRouting(options => options.LowercaseUrls = true);

// Adds the database

var connection = String.Empty;
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddEnvironmentVariables().AddJsonFile("appsettings.Development.json");
    connection = builder.Configuration.GetConnectionString("AZURE_SQL_CONNECTIONSTRING");

}
else
{
    connection = builder.Configuration.GetConnectionString("AZURE_SQL_CONNECTIONSTRING");
}

builder.Services.AddDbContext<KronbarContext>(options =>
    options.UseSqlServer(connection));




// Add the jwt token
var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,

            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
            
            NameClaimType = ClaimTypes.NameIdentifier
            
        };
    });


// Allow cross region requests, havent tested with, but had issues with CORS
builder.Services.AddCors();

//add hashing service
builder.Services.AddScoped<IHashingService, HashingService>();

//add user service
builder.Services.AddScoped<IUserService, UserService>();

//add role service
builder.Services.AddScoped<IRoleService, RoleService>();

//add post service
builder.Services.AddScoped<IPostService, PostService>();

 //add event service
 builder.Services.AddScoped<IEventService, EventService>();
//add eventAttendance service
builder.Services.AddScoped<IEventAttendanceService, EventAttendanceService>();

// Add this line with your other service registrations
builder.Services.AddScoped<IEventTypeService, EventTypeService>();

builder.Services.AddScoped<IShiftRequestService, ShiftRequestService>();

//add email service
builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddScoped<IEmailService, GmailSmtpService>();

builder.Services.AddScoped<IEventTemplateService, EventTemplateService>();

//add token service
builder.Services.AddScoped<ITokenService, TokenService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors(x => x.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:3000"));
} else
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
    //TODO: make this safe
    app.UseCors(x => x.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
   
}

//this is for the https 
app.UseAuthentication();
app.UseHttpsRedirection();
app.UseRouting();

// Moved under router cuz docs say "has to appear between UseRouting and UseEndpoint if they are present"
// Magicly worked after moving
app.UseAuthorization(); 

app.MapControllers();

app.Run();
