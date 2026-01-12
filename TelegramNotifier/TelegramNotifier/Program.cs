using System;
using System.Threading.Tasks;

namespace TelegramNotifier
{
    class Program
    {
        static async Task Main(string[] args)
        {
            string token = "6638958020:AAF4C2lNU3c5zzDsuN71FaTARsUJPx5go8Q";
            string chatId = "-5278352707";

            var bot = new BotService(token);

            await bot.SendFormattedMessageAsync(chatId);

            Console.WriteLine("Форматированное сообщение отправлено!");
            Console.ReadLine();
        }
    }
}