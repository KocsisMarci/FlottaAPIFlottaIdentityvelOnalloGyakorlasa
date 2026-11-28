
namespace FottaIdentity
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Szolgáltatások
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddOpenApi();

            // IdentityServer
            builder.Services.AddIdentityServer()
                .AddInMemoryIdentityResources(Config.IdentityResources)
                .AddInMemoryApiScopes(Config.ApiScopes)
                .AddInMemoryClients(Config.Clients)
                .AddResourceOwnerValidator<FlottaPasswordValidator>()
                .AddProfileService<FlottaProfileService>()
                .AddDeveloperSigningCredential();

            // Alkalmazás felépítése
            var app = builder.Build();

            // Middleware
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseIdentityServer();

            app.MapControllers();

            app.Run();
        }
    }
}
