using DirectoryClassifier.Models;

namespace DirectoryClassifier.Services;

// Dosyaların içeriğini analiz eden fonksiyon
public class SemanticAnalyzer
{
    private const int MaxLines = 80; // İlk kaç satır okunacak
                                    // zaman veya kaynağa göre ayarlanabilir
                                    // arttırmak daha iyi sonuç 

    public void Analyze(string path, DirectoryFeatures features)
    {
        var csFiles = Directory.GetFiles(path, "*.cs", SearchOption.TopDirectoryOnly);
        
        if (csFiles.Length == 0) return;

        int totalUsings = 0;
        int filesWithMain = 0;
        int independentFiles = 0;
        long totalSize = 0;
        int smallFiles = 0;
        int keywordHits = 0;
        int nameHits = 0;

        foreach (var file in csFiles)
        {
            var info = new FileInfo(file);
            totalSize += info.Length;
            if (info.Length < 2048) smallFiles++;

            // İsim benzerliği kontrolü
            if (Path.GetFileNameWithoutExtension(file).Contains(features.DirectoryName, StringComparison.OrdinalIgnoreCase))
            {
                nameHits++;
            }

            try
            {
                var lines = File.ReadLines(file).Take(MaxLines).ToList();
                string content = string.Join("\n", lines);

                // Using sayılarını say
                int uCount = lines.Count(l => l.Trim().StartsWith("using ") && l.Trim().EndsWith(";"));
                totalUsings += uCount;

                // Main metodu kontrolü
                bool mainVar = content.Contains("static void Main") || content.Contains("<Program>") || content.Contains("class Program");
                if (mainVar) filesWithMain++;

                // Bağımsız dosya kriteri: Main içeriyor veya boyutu/using sayısı çok az
                if (mainVar || (uCount < 3 && info.Length < 1500))
                {
                    independentFiles++;
                }
                
                keywordHits += CountKeywords(content);
            }
            catch { /* Okuma hatalarını yoksay */ }
        }

        // verilere göre puan  hesaplanması
        features.AvgFileSize = (double)totalSize / csFiles.Length;
        features.SmallFileRatio = (double)smallFiles / csFiles.Length;
        features.UsingCountAverage = (double)totalUsings / csFiles.Length;
        features.HasMainMethod = filesWithMain > 0;
        features.IndependentFilesRatio = (double)independentFiles / csFiles.Length;
        features.NameSimilarity = (double)nameHits / csFiles.Length;
        features.TopicKeywordDensity = (double)keywordHits / csFiles.Length;
    }

    private int CountKeywords(string content)
    {
        // Temel konu anahtar kelimeleri
        // ihityaca veya kodlama diline göre ekleme/çıkarma yapılabilir
        string[] keywords = { 
            "array", "async", "await", "linq", "pointer", "delegate", "event", 
            "class", "interface", "struct", "enum", "try", "catch", "lambda"
        };
        
        int hits = 0;
        foreach (var kw in keywords)
        {
             if (content.Contains(kw, StringComparison.OrdinalIgnoreCase)) hits++;
        }
        return hits;
    }
}
