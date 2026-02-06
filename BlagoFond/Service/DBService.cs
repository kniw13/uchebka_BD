using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Navigation;
using BlagoFond.Data;
using BlagoFond.Models;
using BlagoFond.Pages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ConfigurationBuilder = Microsoft.Extensions.Configuration.ConfigurationBuilder;

namespace BlagoFond.Services
{
    public class DbService
    {

        private readonly AppDbContext _context;


        public DbService()
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            // Получаем строку подключения из appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");
            optionsBuilder.UseNpgsql(connectionString);

            _context = new AppDbContext();
        }

       
    }
}