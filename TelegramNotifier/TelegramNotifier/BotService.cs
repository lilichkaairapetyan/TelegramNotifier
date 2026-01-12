using System;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;

namespace TelegramNotifier
{
    public class BotService
    {
        private readonly TelegramBotClient _botClient;

        public BotService(string botToken)
        {
            _botClient = new TelegramBotClient(botToken);
        }

        public async Task SendFormattedMessageAsync(string chatId)
        {
            string message = @"
<b>СИСТЕМНОЕ УВЕДОМЛЕНИЕ</b>

<i>Время:</i> " + DateTime.Now.ToString("HH:mm") + @"

<b>СИСТЕМА РАБОТАЕТ</b>

<b>Статистика:</b>
• Пользователей: 247
• Запросов: 1,842
• Время ответа: 127 мс

<b>События:</b>
1. Обновление в 00:00
2. Резервное копирование завершено
3. Пиковая нагрузка в 14:30

❓ <i>Для помощи обратитесь к администратору</i>";

            try
            {
                await _botClient.SendTextMessageAsync(
                    chatId: chatId,
                    text: message,
                    parseMode: ParseMode.Html
                );
                Console.WriteLine("Сообщение отправлено!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}