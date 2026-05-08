using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using UtilityBot.Services;

namespace UtilityBot.Controllers
{
    public class TextMessageController
    {
        private readonly ITelegramBotClient _telegramClient;
        private readonly IStorage _memoryStorage;

        public TextMessageController(ITelegramBotClient telegramBotClient, IStorage memoryStorage)
        {
            _telegramClient = telegramBotClient;
            _memoryStorage = memoryStorage;
        }

        public async Task Handle(Message message, CancellationToken ct)
        {
            switch (message.Text)
            {
                case "/start":
                    // Создаём клавиатуру с выбором функции
                    var buttons = new List<InlineKeyboardButton[]>();
                    buttons.Add(new[]
                    {
                        InlineKeyboardButton.WithCallbackData($" Подсчёт символов", $"symbol"),
                        InlineKeyboardButton.WithCallbackData($" Вычисление суммы чисел", $"summ")
                    });

                    await _telegramClient.SendMessage(message.Chat.Id,
                        $"<b>Наш бот имеет две функции:</b> {Environment.NewLine}" +
                        $"• Подсчёт количества символов в тексте{Environment.NewLine}" +
                        $"• Вычисление суммы чисел (числа вводить через пробел){Environment.NewLine}{Environment.NewLine}" +
                        $"Выберите нужное действие:",
                        cancellationToken: ct,
                        parseMode: ParseMode.Html,
                        replyMarkup: new InlineKeyboardMarkup(buttons));
                    break;

                default:
                    // Обработка текстового сообщения в зависимости от выбранной функции
                    var session = _memoryStorage.GetSession(message.From!.Id);
                    if (string.IsNullOrEmpty(session.Choice))
                    {
                        await _telegramClient.SendMessage(message.Chat.Id,
                            "Сначала выберите функцию в главном меню. Нажмите /start",
                            cancellationToken: ct);
                        return;
                    }

                    switch (session.Choice)
                    {
                        case "symbol":
                            int length = message.Text!.Length;
                            await _telegramClient.SendMessage(message.Chat.Id,
                                $"В вашем сообщении {length} символов.",
                                cancellationToken: ct);
                            break;

                        case "summ":
                            try
                            {
                                var numbers = message.Text!.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                    .Select(double.Parse)
                                    .ToArray();
                                double sum = numbers.Sum();
                                await _telegramClient.SendMessage(message.Chat.Id,
                                    $"Сумма чисел: {sum}.",
                                    cancellationToken: ct);
                            }
                            catch (FormatException)
                            {
                                await _telegramClient.SendMessage(message.Chat.Id,
                                    "Неверный формат. Отправьте числа через пробел, например: 2 3 15",
                                    cancellationToken: ct);
                            }
                            break;

                        default:
                            await _telegramClient.SendMessage(message.Chat.Id,
                                "Неизвестная команда. Нажмите /start для выбора функции.",
                                cancellationToken: ct);
                            break;
                    }
                    break;
            }
        }
    }
}