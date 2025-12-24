using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Ngulik.Data;
using Ngulik.Helper;
using Ngulik.Repository;
using Ngulik.Repository.Impl;
using Ngulik.Service.Impl;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddTransient<UserRepoInterface, UserRepositoryImpl>();
builder.Services.AddTransient<UserServiceInterface, UserServiceImpl>();

// Add DbContext with PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsqlOptions =>
        {
            npgsqlOptions.EnableRetryOnFailure();
        }
    )
);

// Configure JWT Authentication
builder.Services.AddAuthentication(options => //Daftarin Proses Authentikasi
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme; //opsi untuk secara default, app harus cek identitas pake skema jwt bearer
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme; //opsi biar kalo ada orang yg coba login dan jwt dia ga valid, bakal di lempar 401 Unautorized
})
    .AddJwtBearer(OptionsBuilderConfigurationExtensions =>
    {
        OptionsBuilderConfigurationExtensions.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, //yang nerbitin token trusted
            ValidateAudience = true, //audiencenya (yg pake token siapa) dlm case ini https://localhost:7131
            ValidateLifetime = true, //cek apakah token ada kadaluarsanya
            ValidateIssuerSigningKey = true, //token di cek pake secret key
            ValidIssuer = builder.Configuration["JwtSettings:issuer"], //issuernya diambil dari appsettings bagian jwtsettings
            ValidAudience = builder.Configuration["JwtSettings:audience"], //audiencenya diambil dari appsettings bagian jwtsettings
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:secretKey"])) //secretkey diambil dari appsettings bagian jwt settings
        };
    });

builder.Services.AddAuthorization(); //masang authorization di service


//Config JWT Settings
var jwtconfig = new JwtConfig(); //Inisialisasi jwt config
builder.Configuration.GetSection("JwtSettings").Bind(jwtconfig);//ngebind jwtsettings, trus isinya dioper ke jwtconfig
builder.Services.AddSingleton(jwtconfig); //regis singleton (objek ini dibuat cuma sekali selama aplikasi berjalan)

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
