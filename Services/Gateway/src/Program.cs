using Gateway.Dependency;

var builder = WebApplication.CreateBuilder(args);
{
   builder.Services
    .AddAuthService(builder.Configuration)
    .AddCorsService(builder.Configuration)
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

   // builder.WebHost.AddPortGateway(builder.Configuration);
   builder.WebHost.UseUrls(builder.Configuration["ASPNETCORE_URLS"]!);
}


var app = builder.Build();
{
   app.UseCors("AllowFrontend");
   app.UseAuthentication();
   app.UseAuthorization();
   // app.UseHttpsRedirection();
   app.MapReverseProxy();
   app.Run();
}

