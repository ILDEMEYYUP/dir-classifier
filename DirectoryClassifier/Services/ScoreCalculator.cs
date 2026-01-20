using DirectoryClassifier.Models;

namespace DirectoryClassifier.Services;

// Puan hesaplamalarını yapan fonksiyon
public class ScoreCalculator
{
    public (int Score, List<ScoreContribution> Checkpoints) CalculateProjectScore(DirectoryFeatures features)
    {
        var checkpoints = new List<ScoreContribution>();
        int score = 0;

        void Add(string rule, int points)
        {
            score += points;
            checkpoints.Add(new ScoreContribution(rule, points));
        }

        // --- Yapısal işaretler ---
        bool hasProjectFile = features.HasCsproj || features.HasSln || features.HasPackageJson || features.HasPomXml || features.HasGoMod;
        
        if (hasProjectFile) Add("Proje kök dosyası mevcut (.csproj/.sln/package.json/etc.)", 70);
        if (features.HasArtifactDirs) Add("Derleme çıktıları mevcut (bin/obj/Properties/node_modules)", 40);
        if (features.HasConfigFiles) Add("Yapılandırma dosyaları mevcut (json/xml/config)", 20);

        // --- Semantik İçerik ---
        if (features.HasMainMethod) Add("Program.cs veya Main metodu mevcut", 30);
        
        // Dosya boyutu ve karmaşıklık
        if (features.AvgFileSize > 5000) Add("Yüksek ortalama dosya boyutu (>5KB)", 10);
        if (features.UsingCountAverage > 5) Add("Yüksek bağımlılık/karmaşıklık düzeyi", 10);
        
        // Konu/Eğitim işaretleri (Puan azaltma)
        if (features.NameSimilarity > 0.7) Add("Yüksek isim tekrarı (Konu anlatımı sinyali)", -30);
        
        // Semantik nedenle puan azaltma (Eğitim klasörü ipuçları)
        string[] topicHints = { "learn", "stuff", "tutorial", "exercise", "konu", "ders", "ornek", "notlar", "study", "training" };
        if (topicHints.Any(hint => features.DirectoryName.Contains(hint, StringComparison.OrdinalIgnoreCase)))
        {
            Add("Dizin adı eğitim/konu anlatımı içeriyor (Puan azaltma)", -40);
        }

        return (Math.Max(0, score), checkpoints);
    }

    public (int Score, List<ScoreContribution> Checkpoints) CalculateTopicScore(DirectoryFeatures features)
    {
        var checkpoints = new List<ScoreContribution>();
        int score = 0;

        void Add(string rule, int points)
        {
            score += points;
            checkpoints.Add(new ScoreContribution(rule, points));
        }

        // --- Semantik Konu Tespiti ---
        
        // İsim simetrisi (Örn: Array klasöründe Array_1.cs olması)
        if (features.NameSimilarity >= 0.7) Add("Yüksek isim simetrisi (>=70%)", 50);
        else if (features.NameSimilarity >= 0.4) Add("Orta düzey isim simetrisi", 20);

        // Anahtar kelime yoğunluğu
        if (features.TopicKeywordDensity > 0.5) Add("Yüksek konu anahtar kelime yoğunluğu", 40);

        // Bağımsız dosya oranı (Tekil örnekler/demolar)
        if (features.IndependentFilesRatio > 0.8) Add("Yüksek bağımsız dosya oranı", 30);

        // Yapısal eksiklikler (Eğitim materyalleri genellikle temizdir)
        if (!features.HasArtifactDirs) Add("Derleme çıktısı bulunmayan temiz dizin", 20);
        if (!features.HasConfigFiles) Add("Yapılandırma/Metadata dosyası yok", 20);
        
        // Küçük/basit dosyalar
        if (features.AvgFileSize < 2000 && features.CsFileCount > 0) Add("Küçük ortalama dosya boyutu (<2KB)", 15);

        return (Math.Max(0, score), checkpoints);
    }
}
