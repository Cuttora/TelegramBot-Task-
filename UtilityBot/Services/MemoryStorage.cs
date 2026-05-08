using System.Collections.Concurrent;
using UtilityBot.Services;

namespace UtilityBot.Services
{
    public class MemoryStorage : IStorage
    {
        /// <summary>
        /// Хранилище сессий
        /// </summary>
        private readonly ConcurrentDictionary<long, Session> _sessions;

        public MemoryStorage()
        {
            _sessions = new ConcurrentDictionary<long, Session>();
        }

        public Session GetSession(long chatId)
        {
            // Возвращаем существующую сессию или создаём новую
            return _sessions.GetOrAdd(chatId, new Session() { Choice = "" });
        }
    }
}