using FileStoringService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStoringService.Application.Interfaces
{
    public interface IAnalysisQueue
    {
        void Enqueue(Work work);
    }
}
