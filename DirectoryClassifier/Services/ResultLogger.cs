using DirectoryClassifier.Models;
using System.Text;

namespace DirectoryClassifier.Services;

// Sonuçları dosyalara kaydet fonksiyonu
public class ResultLogger
{
    public void LogResults(string outputDir, List<ClassificationResult> results, string scanPath)
    {
        Directory.CreateDirectory(outputDir);

        // Sadece doğrulanmış projeleri içeren sade liste
        var validProjects = results
            .Where(r => r.Classification == ClassificationType.VALID_PROJECT)
            .OrderBy(r => r.FullPath)
            .Select(r => r.FullPath)
            .Distinct()
            .ToList();

        File.WriteAllLines(Path.Combine(outputDir, "projects.txt"), validProjects);

        // Detaylı raporlar
        LogCategory(Path.Combine(outputDir, "topic_sets.txt"), results, ClassificationType.TOPIC_SET);
        LogCategory(Path.Combine(outputDir, "mixed.txt"), results, ClassificationType.MIXED_COLLECTION);
        LogCategory(Path.Combine(outputDir, "unknown.txt"), results, ClassificationType.UNKNOWN);
        LogCategory(Path.Combine(outputDir, "projects_details.txt"), results, ClassificationType.VALID_PROJECT);
    }

    private void LogCategory(string path, List<ClassificationResult> allResults, ClassificationType type)
    {
        var subset = allResults
            .Where(r => r.Classification == type)
            .OrderBy(r => r.FullPath)
            .ToList();

        var sb = new StringBuilder();
        sb.AppendLine($"=== {type} ({subset.Count}) ===");
        sb.AppendLine();

        foreach (var result in subset)
        {
            sb.AppendLine($"YOL: {result.FullPath}");
            sb.AppendLine($"PUANLAR: Proje={result.ProjectScore}, Konu={result.TopicSetScore}");
            
            if (result.AppliedHardRules.Count > 0)
            {
                sb.AppendLine("KURALLAR:");
                foreach(var rule in result.AppliedHardRules) sb.AppendLine($" - {rule}");
            }
            sb.AppendLine("-");
        }

        File.WriteAllText(path, sb.ToString());
    }
}
