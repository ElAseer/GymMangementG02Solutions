using GymMangement;
using GymMangement.Entities.Identity;
using GymMangement.MailHelpers;
using GymMangement.Profiles;
using GymMangement.Repositoires.Classes;
using GymMangement.Repositoires.Interfaces;
using GymMangement.Services.Classes;
using GymMangement.Services.Interfaces;
using GymMangementG01.Contexts;
using GymMangementG01.Repositoires.Classes;
using GymMangementG01.Repositoires.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymMangementG01
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });


            #region Repository

            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMemberShipRepository, MemberShipRepository>();
           
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
           
            builder.Services.AddScoped(typeof(IGenaricRepository<>), typeof(GenaricRepository<>));
           
            builder.Services.AddScoped<IMemberShipService, MemberShipService>();
           
            builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();
           
           
            #endregion

            #region Service
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
            builder.Services.AddScoped<IMailService, MailService>();


            #endregion

            #region Identity
            //Register User Manager || Role Manager || SignIn
            builder.Services.AddIdentity<ApplicationUser ,IdentityRole>(Options=>
            {
                Options.User.RequireUniqueEmail = true;
                Options.Password.RequiredLength = 6;
                Options.Lockout.MaxFailedAccessAttempts = 5;
                Options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);

            }).AddEntityFrameworkStores<GymDbContext>()
              .AddDefaultTokenProviders();
            builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
            {
                options.TokenLifespan = TimeSpan.FromHours(2);
            });
            #endregion

            // IOption
            builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
            });



            //Default life time --> transient
            builder.Services.AddAutoMapper(mapper =>
            {
                mapper.AddProfile(new MappingProfile());
            });
            //builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);
            //builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly, serviceLifetime: ServiceLifetime.Scoped);
            //builder.Services.AddAutoMapper(mapper => mapper.AddProfiles(new[] { new MappingProfile() }));


            var app = builder.Build();

            await app.MigrateAndSeedAsync();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

           app.UseAuthentication(); // who ? token
            app.UseAuthorization();// What ? Authorized

            app.MapStaticAssets();   //Default Read from wwwroot
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
