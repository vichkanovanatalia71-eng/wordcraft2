using System.Diagnostics;
using System.Reflection;
using System.Text;
using Amazon.S3;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.PlatformAbstractions;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Net.Http.Headers;
using Microsoft.OpenApi.Models;
using Quartz;
using WordCraft.Automapper.Profiles;
using WordCraft.Constants;
using WordCraft.Constants.Enums;
using WordCraft.Extensions;
using WordCraft.Quartz.Jobs;
using WordCraft.Notifications.Consumer;
using WordCraft.StreamIo;

namespace WordCraft.Web.Extensions;

public static class ServiceExtensions
{
    public static void ApplySwaggerSettings(this IServiceCollection service)
    {
        string XmlCommentsFilePathContentShare()
        {
            // For PlatformServices used NuGet package Microsoft.Extensions.PlatformAbstractions v1.1.0
            var basePath = PlatformServices.Default.Application.ApplicationBasePath;
            var fileName = typeof(Program).GetTypeInfo().Assembly.GetName().Name + ".xml";
            return Path.Combine(basePath, fileName);
        }
            
        service.AddSwaggerGen(c =>
        {
            c.IncludeXmlComments(XmlCommentsFilePathContentShare());
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "Swagger", Version = "v1" });
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
            {
                Description = @"JWT Authorization header using the Bearer scheme. 
                      Enter 'Bearer' [space] and then your token in the text input below. Example: 'Bearer 12345abcdef'",
                Name = "Authorization",
                In = ParameterLocation.Header,
                BearerFormat = "JWT",
                Scheme = "Bearer"
            });
            c.AddSecurityRequirement(new OpenApiSecurityRequirement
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
    }
    
    public static void UseCustomAuth(this IServiceCollection service, IConfiguration configuration)
    {
        var secret = configuration.GetSection(AuthOptions.SectionName).GetSection("TokenSecret").Value;
        
        service.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(options =>
        {
            Debug.Assert(secret != null, nameof(secret) + " != null");
            options.TokenValidationParameters = new TokenValidationParameters()
            {
                ValidateActor = false,
                ValidateIssuer = false,
                ValidateAudience = false,
                RequireExpirationTime = true,
                ValidateIssuerSigningKey = true,
                ClockSkew = TimeSpan.Zero,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
            };
        });
    }
    
    public static void AddLocalhostCors(this IServiceCollection service, IConfiguration configuration, string environmentName)
    {
        var authOptionsSection = configuration.GetSection(AuthOptions.SectionName);
        var authOptions = authOptionsSection.Get<AuthOptions>();
        var environment = EnvironmentExtension.MapEnvironmentNameToEnum(environmentName);
        
        service.AddCors(options =>
            {
                options.AddPolicy("Dev", builder =>
                {
                    // Allow multiple methods
                    builder.WithMethods("GET", "POST", "PUT", "PATCH", "DELETE", "OPTIONS")
                        .WithHeaders(
                            HeaderNames.Accept,
                            HeaderNames.ContentType,
                            HeaderNames.Authorization,
                            HeaderNames.Baggage,
                            "sentry-trace")
                        .AllowCredentials()
                        .SetIsOriginAllowed(origin =>
                        {
                            if (environment is EnvironmentNames.Dev)
                            {
                                if (origin.Contains("web-dev.word-craft.surdo.org.ua")) return true;
                                if (origin.Contains("web-staging.word-craft.surdo.org.ua")) return true;
                            }

                            if (string.IsNullOrWhiteSpace(origin)) return false;
                            // Allow testing for Local environment
                            if (environment is EnvironmentNames.Local || (environment is EnvironmentNames.Dev &&
                                                                          origin.StartsWith("https://localhost")))
                                return true;
                            // Check if it's correct for Dev, Stage and Prod environments
                            return ValidateHost(origin, authOptions!.BaseDomain);
                        });
                });
                
                options.AddPolicy("AllowSpecificEndpoint", policy =>
                {
                    policy.WithMethods("GET", "POST", "PUT", "PATCH", "DELETE", "OPTIONS")
                        .WithHeaders(
                            HeaderNames.Accept,
                            HeaderNames.ContentType,
                            HeaderNames.Authorization,
                            HeaderNames.Baggage,
                            "sentry-trace")
                        .AllowCredentials()
                        .SetIsOriginAllowed(origin =>
                        {
                            return true;
                        });
                });
            }
        );
    }
    
    public static void ConfigurationsSetUp(this IServiceCollection service, IConfiguration configuration)
    {
        var mailSettingsSection = configuration.GetSection(MailSettings.SectionName);
        service.Configure<MailSettings>(mailSettingsSection);
        var authSettingsSection = configuration.GetSection(AuthOptions.SectionName);
        service.Configure<AuthOptions>(authSettingsSection);
        var rabbitMqSection = configuration.GetSection(RabbitMqOptions.SectionName);
        service.Configure<RabbitMqOptions>(rabbitMqSection);
        var firebaseSection = configuration.GetSection(FirebaseOptions.SectionName);
        service.Configure<FirebaseOptions>(firebaseSection);
    }
    
    public static void ConfigureAutomapper(this IServiceCollection service)
    {
        service.AddAutoMapper(typeof(UserProfile));
        service.AddAutoMapper(typeof(PaginatedListProfile));
        service.AddAutoMapper(typeof(OrderProfile));
        service.AddAutoMapper(typeof(CompanyProfile));
        service.AddAutoMapper(typeof(TagsProfile));
        service.AddAutoMapper(typeof(PlanProfile));
        service.AddAutoMapper(typeof(CallsProfile));
        service.AddAutoMapper(typeof(NotificationProfile));
    }
    
    public static void ConfigureStorage(this IServiceCollection service, IConfiguration configuration)
    {
        var optionsSection = configuration.GetSection(BucketOptions.SectionName);
        service.Configure<BucketOptions>(optionsSection);
        
        var options = optionsSection.Get<BucketOptions>();
        
        service.AddTransient(_ => new AmazonS3Client(options?.AccessKey, options?.SecretKey,
                new AmazonS3Config
                {
                    ServiceURL = options?.S3ServerUrl,
                    ForcePathStyle = true
                }
            )
        );
    }

    public static void ConfigureStreamIo(this IServiceCollection service, IConfiguration configuration)
    {
        var streamIoSection = configuration.GetSection(StreamIoOptions.SectionName);
        service.Configure<StreamIoOptions>(streamIoSection);
        var options = streamIoSection.Get<StreamIoOptions>();
        
        // Stream IO
        service.AddSingleton<IStreamChatService>(provider => 
            new StreamChatService(options.Key, options.Secret));
    }

    public static void ConfigureQuartzInfrastructure(this IServiceCollection service)
    {
        service.AddQuartz();

        service.AddQuartzHostedService();
        service.ConfigureOptions<CheckTodayNotificationsJobSetup>();
    }

    public static void SetConsumers(this IServiceCollection service)
    {
        service.AddHostedService<RabbitMqListener>();
    }
    
    private static bool ValidateHost(string origin, string baseDomain)
    {
        return Uri.TryCreate(origin, UriKind.Absolute, out var uri) &&
               (uri.Host.ToLower() == baseDomain ||
                uri.Host.ToLower() == ApiSettings.ApiSwaggerSeparatorValue + baseDomain);
    }

}