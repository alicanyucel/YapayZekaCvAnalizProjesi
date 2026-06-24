using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using YapayZekaCVAnalizi.Domain.Entities;
using YapayZekaCVAnalizi.Infrastructure.Context;

namespace YapayZekaCVAnalizi.WebAPI.Middlewares
{
    public static class ExtensionsMiddleware
    {
        public static void CreateFirstUser(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("ExtensionsMiddleware");

            try
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                dbContext.Database.Migrate();

                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

                if (!userManager.Users.Any(p => p.UserName == "admin"))
                {
                    AppUser user = new()
                    {
                        UserName = "admin",
                        Email = "admin@admin.com",
                        FirstName = "Ali Can",
                        LastName = "Yücel",
                        EmailConfirmed = true
                    };

                    userManager.CreateAsync(user, "1").GetAwaiter().GetResult();
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Veritabanı başlatılamadı veya admin kullanıcısı oluşturulamadı. Uygulama veritabanı olmadan çalışmaya devam edecek.");
            }
        }
    }
}
