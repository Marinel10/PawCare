namespace PawCare
{
    using Data;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.CodeAnalysis.CSharp.Syntax;
    using Microsoft.EntityFrameworkCore;
    using PawCare.Infrastructure.Extensions;
    using PawCare.Services.Core.Contracts;
    using PawCare.Services.Core.Services;


    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            string connectionString = builder.Configuration
                .GetConnectionString("SqlServerConnection")
                ?? throw new InvalidOperationException("Connection string 'SqlServerConnection' not found.");



            builder.Services.AddDbContext<PawCareDbContext>(options =>
            { 
                options.UseSqlServer(connectionString);             
            });



            builder.Services.AutoRegisterRepositoryAssebmly(typeof(PawCareDbContext).Assembly);



            //Service
            builder.Services.AddScoped<IPetService, PetService>();
            builder.Services.AddScoped<ISpeciesService, SpeciesService>();
            builder.Services.AddScoped<IBreedService, BreedService>();
            builder.Services.AddScoped<IAppointmentService, AppointmentService>();
            builder.Services.AddScoped<IProcedureService, ProcedureService>();


            builder.Services.AddDatabaseDeveloperPageExceptionFilter();



            builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
            {

                ConfigureIdentityOptions(builder.Configuration, options);


            }).AddRoles<IdentityRole>()
              .AddUserManager<UserManager<IdentityUser>>()
              .AddSignInManager<SignInManager<IdentityUser>>()
              .AddDefaultTokenProviders()
              .AddDefaultUI()
              .AddEntityFrameworkStores<PawCareDbContext>();



            builder.Services.AddControllersWithViews();

            WebApplication app = builder.Build();


            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                
                app.UseHsts();
            }


            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();


            app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");


            app.UseAuthentication();
            app.UseAuthorization();

            app.UseAdminHomePageRedirect("/Admin/Home");

            // API Controllers
            app.MapControllers();


            // MVC Controllers
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");


            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.MapRazorPages();


            app.AddDefaultRoles(app.Configuration);


            app.Run();
        }

        private static void ConfigureIdentityOptions(ConfigurationManager configuration, IdentityOptions options)
        {
            options.SignIn.RequireConfirmedAccount = configuration
                .GetValue<bool>("IdentitySettings:SignIn:RequireConfirmedAccount");

            options.Password.RequireDigit = configuration
                .GetValue<bool>("IdentitySettings:Password:RequireDigit");

            options.Password.RequireLowercase = configuration
                .GetValue<bool>("IdentitySettings:Password:RequireLowercase");

            options.Password.RequireUppercase = configuration
                .GetValue<bool>("IdentitySettings:Password:RequireUppercase");

            options.Password.RequireNonAlphanumeric = configuration
                .GetValue<bool>("IdentitySettings:Password:RequireNonAlphanumeric");

            options.Password.RequiredLength = configuration
                .GetValue<int>("IdentitySettings:Password:RequiredLength");

            options.Password.RequiredUniqueChars = configuration
                .GetValue<int>("IdentitySettings:Password:RequiredUniqueChars");

            options.User.RequireUniqueEmail = configuration
                .GetValue<bool>("IdentitySettings:User:RequireUniqueEmail");
        }
    }
}
