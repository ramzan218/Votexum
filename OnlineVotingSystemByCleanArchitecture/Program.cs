using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;

using OnlineVotingSystemByCleanArchitecture.Infrastructure;
using System;
using OnlineVotingSystemByCleanArchitecture.Application.UseCases;
using OnlineVotingSystemByCleanArchitecture.Domain.Interfaces;
using OnlineVotingSystemByCleanArchitecture.Infrastructure.Repositories;

namespace OnlineVotingSystemByCleanArchitecture
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=UpdatedElectionSystem;Integrated Security=True;"));
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<LoginUseCase>();
            builder.Services.AddScoped<SignUpUseCase>();
            builder.Services.AddScoped<ContactUseCase>();
            builder.Services.AddScoped<UserDetailUseCase>();
            builder.Services.AddScoped<UpcomingElectionsUseCase>();
            builder.Services.AddScoped<UpcomingRegisterUseCase>();
            builder.Services.AddScoped<CastVoteUseCase>();
            builder.Services.AddScoped<VoteCastingUseCase>();
            builder.Services.AddScoped<VoteUseCase>();
            builder.Services.AddScoped<AddElectionUseCase>();

            var app = builder.Build();



            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=LoginPage}/{action=Login}/{id?}");

            app.Run();
        }
    }
}
