using DirectoryClassifier.Services;
using DirectoryClassifier.Models;
using Microsoft.Extensions.DependencyInjection;

// Servislerin yapılandırılması (Dependency Injection)
var serviceProvider = new ServiceCollection()
    .AddSingleton<SemanticAnalyzer>()
    .AddSingleton<DirectoryScanner>()
    .AddSingleton<ScoreCalculator>()
    .AddSingleton<Classifier>()
    .AddSingleton<ResultLogger>()
    .BuildServiceProvider();

// Komut satırı argümanlarını veya kullanıcı girişini al
string scanPath;
string outputPath;

if (args.Length == 0)
{
    Console.WriteLine("=== C# Dizin Sınıflandırıcı v2.5 ===");
    Console.Write("Taranacak klasör yolunu girin: ");
    string? input = Console.ReadLine();
    while (string.IsNullOrWhiteSpace(input) || !Directory.Exists(input))
    {
        Console.WriteLine("Geçersiz yol. Lütfen tekrar deneyin.");
        Console.Write("Klasör yolu: ");
        input = Console.ReadLine();
    }
    scanPath = input;
    outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output");
}
else
{
    scanPath = args[0];
    outputPath = args.Length > 1 ? args[1] : Path.Combine(Directory.GetCurrentDirectory(), "output");
}

// Yolları tam dosya yoluna çevir
scanPath = Path.GetFullPath(scanPath);
outputPath = Path.GetFullPath(outputPath);

Console.WriteLine();
Console.WriteLine($"Hedef: {scanPath}");
Console.WriteLine($"Çıktı: {outputPath}");
Console.WriteLine("İşlem başlatıldı...");
Console.WriteLine("--------------------------------------------------");

var scanner = serviceProvider.GetRequiredService<DirectoryScanner>();
var classifier = serviceProvider.GetRequiredService<Classifier>();
var logger = serviceProvider.GetRequiredService<ResultLogger>();

var allResults = new List<ClassificationResult>();
int count = 0;

// 1. Aşama: Tarama ve İlk Değerlendirme
foreach (var features in scanner.Scan(scanPath))
{
    var result = classifier.Classify(features);
    allResults.Add(result);
    count++;
    
    // Her 10 klasörde bir ilerleme belirtisi
    if (count % 10 == 0) Console.Write(".");
}

Console.WriteLine($"\n\nTarama bitti. {count} dizin incelendi.");
Console.WriteLine("Küresel kurallar uygulanıyor (Kapsayıcı filtreleme)...");

// 2. Aşama: Küresel Kuralların Uygulanması (Refinement)
classifier.ApplyGlobalRules(allResults);

// 3. Aşama: Sonuçların Kaydedilmesi
Console.WriteLine("Raporlar oluşturuluyor...");
logger.LogResults(outputPath, allResults, scanPath);

Console.WriteLine("--------------------------------------------------");
Console.WriteLine($"Tamamlandı. Raporlar '{Path.GetFileName(outputPath)}' klasöründe.");

if (args.Length == 0)
{
    Console.WriteLine("\nÇıkmak için bir tuşa basın...");
    Console.ReadKey();
}
