using FileStoringService.Domain.Entities;
using System.Collections.Concurrent;

namespace FileStoringService.Infrastructure.Analysis
{
    /// <summary>
    /// Очередь фоновых задач анализа файлов.
    /// </summary>
    public class AnalysisBackgroundQueue
    {
        private readonly ConcurrentQueue<Work> _queue = new();

        /// <summary>
        /// Добавляет работу в очередь.
        /// </summary>
        public void Enqueue(Work work)
        {
            _queue.Enqueue(work);
        }

        /// <summary>
        /// Пытается извлечь работу из очереди.
        /// </summary>
        public bool TryDequeue(out Work? work)
        {
            return _queue.TryDequeue(out work);
        }
    }
}
