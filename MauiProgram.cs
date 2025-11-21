using FindMyPhotosMaui.Authentication;
using FindMyPhotosMaui.Interface;
using FindMyPhotosMaui.Services;
using Microsoft.Extensions.Logging;

namespace FindMyPhotosMaui
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                //.UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<AuthenticationService>();
            builder.Services.AddSingleton<ISecureStorageService, SecureStorageService>();
            builder.Services.AddScoped<CustomAuthenticationStateProvider, CustomAuthenticationStateProvider>();
            builder.Services.AddAuthorizationCore();
            // Add services to the container.
            //builder.Services.AddDbContext<ApplicationDBContext>(options =>
            //    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            //builder.Services.AddIdentityCore<ApplicationUser, IdentityRole>();

                //.AddIdentityCore<ApplicationUser, IdentityRole>().AddEntityFrameworkStores<ApplicationDBContext>();

            //builder.Services.AddSingleton(serviceProvider =>
            //{
            //    var dbPath = Path.Combine
            //})

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
