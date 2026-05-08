using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text;
using Telegram.Bot;
using UtilityBot;
using UtilityBot.Controllers;
using UtilityBot.Services;

namespace UtilityBot
{
    internal class Program
    {
        public static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.Unicode;

            var host = new HostBuilder()
                .ConfigureServices((hostContext, services) => ConfigureServices(services))
                .UseConsoleLifetime()
                .Build();

            Console.WriteLine("Сервис запущен");
            await host.RunAsync();
            Console.WriteLine("Сервис остановлен");
        }

        static void ConfigureServices(IServiceCollection services)
        {
            // Регистрируем клиент Telegram
            services.AddSingleton<ITelegramBotClient>(provider
                => new TelegramBotClient("8507698669:AAGlXMrCq15QqEyg1Q1rxBTGzzTS7EJLRv4"));

            // Хранилище сессий
            services.AddSingleton<IStorage, MemoryStorage>();

            // Контроллеры
            services.AddSingleton<TextMessageController>();
            services.AddSingleton<InlineKeyboardController>();

            // Сам бот
            services.AddHostedService<Bot>();
        }
    }
}