
using Service.Auth.Common;
using Service.Auth.Context;

var builder = WebApplication.CreateBuilder(args);
{
   builder.Services
      .AddAuthDbContext(builder.Configuration)
      .AddCommon()
      .AddControllers();
}

var app = builder.Build();


var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation(
   "ASPNETCORE_ENVIRONMENT = {Environment}",
   app.Environment.EnvironmentName
);


{
   app.MapControllers();
   app.Run();
}

