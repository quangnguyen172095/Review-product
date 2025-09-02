using API.AutoMapper;
using API.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// AutoMapper
builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

// JWT AUTH
var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

// EDM MODEL FOR ODATA
IEdmModel GetEdmModel()
{
    var edmBuilder = new ODataConventionModelBuilder();
    edmBuilder.EntitySet<Product>("Products");
    edmBuilder.EntitySet<Category>("Categories");
    return edmBuilder.GetEdmModel();
}

// Controllers + Formatters + OData
builder.Services.AddControllers()
    .AddOData(opt => opt
        .AddRouteComponents("odata", GetEdmModel())
        .Select().Filter().Expand().OrderBy().Count().SetMaxTop(100))
    .AddXmlSerializerFormatters();

// Swagger
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<AssPrnContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("DB"));
});

// ✅ CORS: Chỉ rõ origin gọi (port của WebApp MVC)
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5211") // Port của WebApp
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // Nếu bạn dùng cookie
    });
});

var app = builder.Build();

// ✅ Đặt UseCors TRƯỚC các middleware khác
app.UseCors("CorsPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
