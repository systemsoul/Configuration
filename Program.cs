using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Intek_BackofficeConfig.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddApplicationServices(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.AllowAnyOrigin();
        builder.AllowAnyMethod();
        builder.AllowAnyHeader();
        builder.SetIsOriginAllowed((host) => true);
    });
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllers()
    .AddApplicationPart(typeof(Intek_BackofficeConfig.Controllers.ConfigurationController).Assembly);
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.Authority = builder.Configuration[
            "Authentication:Authority"];

        options.RequireHttpsMetadata = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuer = false,
            ClockSkew = TimeSpan.FromMinutes(3),
        };
    });

builder.Services.AddSwaggerGen(cfg =>
{
    var xmlCommentsFile = Directory.GetFiles(AppContext.BaseDirectory, "*.xml", SearchOption.TopDirectoryOnly).ToList();
    xmlCommentsFile.ForEach(xmlFile => cfg.IncludeXmlComments(xmlFile, true));


    cfg.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please insert JWT with Bearer into field",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey
    });
    cfg.AddSecurityRequirement(new OpenApiSecurityRequirement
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
            new string[] { }
        }
    });
});

//builder.Services.Configure<JsonOptions>(options =>
//{
//    options.SerializerOptions.TypeInfoResolver = new DefaultJsonTypeInfoResolver
//    {
//        Modifiers =
//        {
//            ti =>
//            {
//                if (ti.Type == typeof(FormElement))
//                {
//                    ti.PolymorphismOptions = new JsonPolymorphismOptions
//                    {
//                        TypeDiscriminatorPropertyName = "$type",
//                        DerivedTypes =
//                        {
//                            new JsonDerivedType(typeof(FormField), "field"),
//                            new JsonDerivedType(typeof(FormGroupConfig), "group")
//                        }
//                    };
//                }
//            }
//        }
//    };
//});


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

// builder.Services.AddSwaggerGen(cfg =>
// {
//
//     // cfg.SwaggerDoc("v1", new OpenApiInfo { Title = "", Version = "v1" });
//     //
//     // var xmlCommentsFile = Directory.GetFiles(AppContext.BaseDirectory, "*.xml", SearchOption.TopDirectoryOnly).ToList();
//     // xmlCommentsFile.ForEach(xmlFile => cfg.IncludeXmlComments(xmlFile, true));
//
//
// });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider
        .GetRequiredService<ConfigurationDatabaseInitializer>()
        .InitializeAsync();
}

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI(x =>
{
    x.DocExpansion(DocExpansion.None);

    x.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");

    x.DefaultModelsExpandDepth(-1);
});

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

//app.MapGet("/api/configs/{client}",
//    (string client, IConfigProvider provider) =>
//    {
//        var config = provider.Get(client);
//        return Results.Ok(config);
//    })
//   .WithName("GetClientConfig")
//   .WithTags("Configuration");

app.Run();
