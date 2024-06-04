using WordCraft.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);
{
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    // custom service extensions
    
    builder.Services.AddDI();
    builder.Services.ApplySwaggerSettings();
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

    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}