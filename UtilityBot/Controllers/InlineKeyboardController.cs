using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using UtilityBot.Services;

namespace UtilityBot.Controllers
{
    public class InlineKeyboardController
    {
        private readonly IStorage _memoryStorage;
        private readonly ITelegramBotClient _telegramClient;

        public InlineKeyboardController(ITelegramBotClient telegramBotClient, IStorage memoryStorage)
        {
            _telegramClient = telegramBotClient;
            _memoryStorage = memoryStorage;
        }

        public async Task Handle(CallbackQuery? callbackQuery, CancellationToken ct)
        {
            if (callbackQuery?.Data == null)
                return;

            // Сохраняем выбор пользователя
            _memoryStorage.GetSession(callbackQuery.From.Id).Choice = callbackQuery.Data;

            // Генерируем ответ
            string choiceText = callbackQuery.Data switch
            {
                "symbol" => "Подсчёт символов",
                "summ" => "Вычисление суммы чисел",
                _ => string.Empty
            };

            // Отправляем подтверждение
            await _telegramClient.SendMessage(callbackQuery.From.Id,
                $"<b>Выбрана функция: {choiceText}</b>{Environment.NewLine}" +
                $"Теперь отправьте сообщение с текстом или числами.",
                cancellationToken: ct,
                parseMode: ParseMode.Html);
        }
    }
}