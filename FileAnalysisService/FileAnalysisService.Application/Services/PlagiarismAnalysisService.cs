using FileAnalysisService.Application.DTOs;
using FileAnalysisService.Application.Interfaces;
using FileAnalysisService.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;

namespace FileAnalysisService.Application.Services
{
    /// <summary>
    /// Сервис анализа файлов на плагиат.
    /// </summary>
    public class PlagiarismAnalysisService(
        IReportRepository repo,
        IFileReader reader,
        IConfiguration configuration,
        ILogger<PlagiarismAnalysisService> logger) : IAnalysisService
    {
        private readonly IReportRepository _repo = repo;
        private readonly IFileReader _reader = reader;
        private readonly double _thresholdPercent = configuration.GetValue<double>("Analysis:PlagiarismThreshold", 70.0);
        private readonly ILogger<PlagiarismAnalysisService> _logger = logger;
        private static readonly char[] separator = [' ', '\t', '\n', '\r'];

        /// <summary>
        /// Выполняет анализ файла, сравнивая его с предыдущими работами, и возвращает отчёт.
        /// </summary>
        public async Task<AnalysisReport> AnalyzeFileAsync(string workId, string studentName, string filePath)
        {
            _logger.LogInformation("Начало анализа работы: WorkId={WorkId}, StudentName='{StudentName}', FilePath='{FilePath}'", workId, studentName, filePath);

            string newText = await _reader.ReadTextAsync(filePath);
            HashSet<string> newShingles = TextToShingles(newText, 3);

            List<AnalysisReport> previousReports = await _repo.GetAllAsync();
            bool isPlagiarized = false;

            foreach (AnalysisReport report in previousReports)
            {
                if (report.StudentName.Equals(studentName, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string oldText = await _reader.ReadTextAsync(report.FilePath);
                HashSet<string> oldShingles = TextToShingles(oldText, 3);
                double similarity = JaccardSimilarity(newShingles, oldShingles) * 100.0;

                if (similarity >= _thresholdPercent)
                {
                    isPlagiarized = true;
                    _logger.LogInformation("Обнаружен плагиат: WorkId={WorkId}, совпадение={Similarity:F2}%", workId, similarity);
                    break;
                }
            }

            AnalysisReport newReport = new()
            {
                WorkId = workId,
                StudentName = studentName,
                FilePath = filePath,
                IsPlagiarized = isPlagiarized,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(newReport);
            await _repo.SaveChangesAsync();

            _logger.LogInformation("Анализ завершён: WorkId={WorkId}, IsPlagiarized={IsPlagiarized}", newReport.WorkId, newReport.IsPlagiarized);

            return newReport;
        }

        /// <summary>
        /// Получает список отчётов по указанной работе.
        /// </summary>
        public async Task<List<AnalysisReportDto>> GetReportsByWorkIdAsync(string workId)
        {
            List<AnalysisReport> reports = await _repo.GetByWorkIdAsync(workId);
            return reports.Select(r => new AnalysisReportDto
            {
                WorkId = r.WorkId,
                StudentName = r.StudentName,
                IsPlagiarized = r.IsPlagiarized,
                CreatedAt = r.CreatedAt
            }).ToList();
        }

        /// <summary>
        /// Преобразует текст в набор шинглов длиной k слов.
        /// </summary>
        private static HashSet<string> TextToShingles(string text, int k)
        {
            string normalized = Regex.Replace(text.ToLowerInvariant(), @"[^\p{L}\p{N}\s]+", " ");
            string[] words = normalized.Split(separator, StringSplitOptions.RemoveEmptyEntries);
            HashSet<string> shingles = [];
            if (words.Length < k)
            {
                return [.. words];
            }

            for (int i = 0; i <= words.Length - k; i++)
            {
                _ = shingles.Add(string.Join(' ', words[i..(i + k)]));
            }

            return shingles;
        }

        /// <summary>
        /// Вычисляет коэффициент Жаккара для двух множеств шинглов.
        /// </summary>
        private static double JaccardSimilarity(HashSet<string> a, HashSet<string> b)
        {
            if (a.Count == 0 && b.Count == 0)
            {
                return 1.0;
            }

            int inter = a.Intersect(b).Count();
            int union = a.Union(b).Count();
            return union == 0 ? 0.0 : (double)inter / union;
        }
    }
}