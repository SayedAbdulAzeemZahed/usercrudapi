using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using UserCrudApi.Configurations;
using UserCrudApi.Data;
using UserCrudApi.Data.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddLog4Net();

builder.Services.AddDbContext<UserDBContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("UserCrudApiConnection"));
});

builder.Services.AddControllers()
    .AddNewtonsoftJson()
    .AddXmlDataContractSerializerFormatters();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer" , new OpenApiSecurityScheme
    {
        Name = "Authorization" ,
        Type = SecuritySchemeType.Http ,
        Scheme = "Bearer" ,
        BearerFormat = "JWT" ,
        In = ParameterLocation.Header
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new List<string>()
        }
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular" , p =>
        p.AllowAnyHeader()
         .AllowAnyMethod()
         .AllowCredentials()
         .SetIsOriginAllowed(_ => true));
});

builder.Services.AddAutoMapper(typeof(AutoMapperConfig));
builder.Services.AddScoped<IUserRepository , UserRepository>();
builder.Services.AddScoped(typeof(IUserCommonRepository<>) , typeof(CommonRepository<>));

var keyGoogle = Encoding.UTF8.GetBytes(builder.Configuration["JWTSecretforGoogle"]);
var keyMicrosoft = Encoding.UTF8.GetBytes(builder.Configuration["JWTSecretMicrosoft"]);
var keyLocal = Encoding.UTF8.GetBytes(builder.Configuration["JWTSecretLocal"]);

var googleIssuer = builder.Configuration["GoogleIssuer"];
var microsoftIssuer = builder.Configuration["MicrosoftIssuer"];
var localIssuer = builder.Configuration["LocalIssuer"];

var googleAudience = builder.Configuration["GoogleAudience"];
var microsoftAudience = builder.Configuration["MicrosoftAudience"];
var localAudience = builder.Configuration["LocalAudience"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "DynamicJwt";
    options.DefaultChallengeScheme = "DynamicJwt";
})
.AddPolicyScheme("DynamicJwt" , "Dynamic JWT" , options =>
{
    options.ForwardDefaultSelector = context =>
    {
        var auth = context.Request.Headers.Authorization.ToString();
        if ( string.IsNullOrWhiteSpace(auth) || !auth.StartsWith("Bearer ") )
            return "LoginForLocalUsers";

        try
        {
            var token = auth["Bearer ".Length..].Trim();
            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
            var policy = jwt.Claims.FirstOrDefault(c => c.Type == "policy")?.Value;

            return policy switch
            {
                "Google" => "LoginForGoogleUsers",
                "Microsoft" => "LoginForMicrosoftUsers",
                _ => "LoginForLocalUsers"
            };
        }
        catch
        {
            return "LoginForLocalUsers";
        }
    };
})
.AddJwtBearer("LoginForGoogleUsers" , options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true ,
        IssuerSigningKey = new SymmetricSecurityKey(keyGoogle) ,
        ValidateIssuer = true ,
        ValidIssuer = googleIssuer ,
        ValidateAudience = true ,
        ValidAudience = googleAudience
    };
})
.AddJwtBearer("LoginForMicrosoftUsers" , options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true ,
        IssuerSigningKey = new SymmetricSecurityKey(keyMicrosoft) ,
        ValidateIssuer = true ,
        ValidIssuer = microsoftIssuer ,
        ValidateAudience = true ,
        ValidAudience = microsoftAudience
    };
})
.AddJwtBearer("LoginForLocalUsers" , options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true ,
        IssuerSigningKey = new SymmetricSecurityKey(keyLocal) ,
        ValidateIssuer = true ,
        ValidIssuer = localIssuer ,
        ValidateAudience = true ,
        ValidAudience = localAudience
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("LocalOnly" , p => p.RequireClaim("policy" , "Local"));
    options.AddPolicy("GoogleOnly" , p => p.RequireClaim("policy" , "Google"));
    options.AddPolicy("MicrosoftOnly" , p => p.RequireClaim("policy" , "Microsoft"));
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseCors("AllowAngular");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
