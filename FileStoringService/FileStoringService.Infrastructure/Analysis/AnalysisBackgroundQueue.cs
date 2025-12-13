using FileStoringService.Domain.Entities;
using System.Collections.Concurrent;

namespace FileStoringService.Infrastructure.Analysis
{
    public class AnalysisBackgroundQueue
    {
        private readonly ConcurrentQueue<Work> _queue = new();
        public void Enqueue(Work work)
        {
            _queue.Enqueue(work);
        }

        public bool TryDequeue(out Work? work)
        {
            return _queue.TryDequeue(out work);
        }
    }
}
