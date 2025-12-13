using FileStoringService.Application.Interfaces;
using FileStoringService.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace FileStoringService.Infrastructure.Analysis
{
    /// <summary>
    /// Реализация очереди для уведомления о новых работах через HTTP.
    /// </summary>
    public class HttpAnalysisNotifier(IServiceProvider serviceProvider) : IAnalysisQueue
    {
        private readonly IServiceProvider _serviceProvider = serviceProvider;

        public void Enqueue(Work work)
        {
            AnalysisBackgroundQueue queue = _serviceProvider.GetRequiredService<AnalysisBackgroundQueue>();
            queue.Enqueue(work);
        }
    }
}
