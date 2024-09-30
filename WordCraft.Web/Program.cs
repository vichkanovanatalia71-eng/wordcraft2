using WordCraft.Exceptions.Middlewares;
using WordCraft.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);
{
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    // custom service extensions
    
    builder.Services.AddDI();
    builder.Services.ApplySwaggerSettings();
    builder.Services.AddDatabaseContexts(builder.Configuration);
    builder.Services.UseCustomAuth(builder.Configuration);
    builder.Services.AddLocalhostCors(builder.Configuration, builder.Environment.EnvironmentName);
    builder.Services.ConfigurationsSetUp(builder.Configuration);
    builder.Services.AddFluentValidator();
    builder.Services.ConfigureAutomapper();
    builder.Services.ConfigureStorage(builder.Configuration);
    builder.Services.ConfigureStreamIo(builder.Configuration);
    builder.Services.ConfigureQuartzInfrastructure();
    builder.Services.SetConsumers();
}


var app = builder.Build();
{
    var isSwaggerEnabled = app.Configuration.GetSection("EnableSwagger").Value;

    if (isSwaggerEnabled != null && bool.Parse(isSwaggerEnabled))
    {
        app.UseDeveloperExceptionPage();
        app.UseSwagger();
        app.UseSwaggerUI(c =>
            c.SwaggerEndpoint("/swagger/v1/swagger.json", $"WordCraft {builder.Environment.EnvironmentName}"));
    }
    app.UseCors("AllowSpecificEndpoint");
    app.UseCors("Dev");
    app.UseMiddleware<ErrorHandlerMiddleware>();
    app.UseHttpsRedirection();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}