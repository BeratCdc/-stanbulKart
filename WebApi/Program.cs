using BusinessLayer.Abstract;
using BusinessLayer.Concrete;
using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];
var jwtKey = builder.Configuration["Jwt:Key"];
builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<ICardDal, DapperCardRepository>();
builder.Services.AddScoped<ICardService, CardManager>();
builder.Services.AddScoped<ICampaignService, CampaignManager>();
builder.Services.AddScoped<ICampaignDal, DapperCampaignRepository>();
builder.Services.AddScoped<ICardSubscriptionService, CardSubscriptionManager>();
builder.Services.AddScoped<ICardSubscriptionDal, DapperCardSubscriptionRepository>();
builder.Services.AddScoped<ISubscriptionPackageService, SubscriptionPackageManager>();
builder.Services.AddScoped<ISubscriptionPackageDal, DapperSubscriptionPackageRepository>();
builder.Services.AddScoped<ICardTransactionService, CardTransactionManager>();
builder.Services.AddScoped<ICardTransactionDal, DapperCardTransactionRepository>();
builder.Services.AddScoped<IUserService, UserManager>();
builder.Services.AddScoped<IUserDal, DapperUserRepository>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, // Bileti ben mi kestim? Kontrol et.
            ValidateAudience = true, // Bilet doðru kapýya mý geldi? Kontrol et.
            ValidateLifetime = true, // Biletin süresi dolmuþ mu? Kontrol et.
            ValidateIssuerSigningKey = true, // Biletin üzerindeki mühür benim gizli þifremle ayný mý? Kontrol et.
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "IstanbulKart.WebApi", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Token'ýnýzý buraya girin. Örnek: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    });
});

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
