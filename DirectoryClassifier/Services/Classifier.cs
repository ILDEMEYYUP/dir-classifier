using DirectoryClassifier.Models;

namespace DirectoryClassifier.Services;

// Sınıflandırma mantığını yürüten ana sınıf
public class Classifier
{
    private readonly ScoreCalculator _calculator;


    public Classifier(ScoreCalculator calculator)
    {
        _calculator = calculator;
    }

    // ana fonk.
    public ClassificationResult Classify(DirectoryFeatures features)
    {
        var result = new ClassificationResult
        {
            FullPath = features.FullPath.Trim()
        };

        // 1. Temel Puanları hesaplama
        var (pScore, pReasons) = _calculator.CalculateProjectScore(features);
        var (tScore, tReasons) = _calculator.CalculateTopicScore(features);

        result.ProjectScore = pScore; // projenin puanı
        result.TopicSetScore = tScore; // konunun puanı
        result.ScoreDetails.AddRange(pReasons); // projenin puanı nedenleri
        result.ScoreDetails.AddRange(tReasons); // konunun puanı nedenleri

        // --- BASKIN SEMANTİK KURALLAR (Konu/Eğitim Önceliği) ---

        // Kural 4: İsim Simetrisi (En Güçlü Kural)
        // Eğer dosya isimleri klasör adını tekrar ediyorsa bu bir eğitim setidir.
        if (features.NameSimilarity >= 0.7 && features.CsFileCount > 1)
        {
            result.Classification = ClassificationType.TOPIC_SET;
            result.AddHardRule("Kural 4: İsim Simetrisi (Zorunlu TOPIC_SET)");
            return result; 
        }

        // Kural 2: Entropi / Metadata (Saf Kod Filtresi)
        // Hiçbir ayar dosyası veya proje dosyası yoksa sadece koddur.
        bool pureCode = features.CsFileCount > 0 
                        && !features.HasConfigFiles 
                        && !features.HasWebFiles 
                        && !features.HasSln 
                        && !features.HasCsproj
                        && !features.HasPackageJson
                        && !features.HasArtifactDirs;
        
        if (pureCode)
        {
             result.Classification = ClassificationType.TOPIC_SET;
             result.AddHardRule("Kural 2: Saf Kod Filtresi (TOPIC_SET)");
             return result;
        }

        // Bağımsız Dosya Oranı (Demo/Eğitim materyali deseni)
        // Proje dosyası olsa bile, içerik bağımsız dosyalardan oluşuyorsa konudur.
        if (features.IndependentFilesRatio >= 0.8 && features.CsFileCount > 3)
        {
             result.Classification = ClassificationType.TOPIC_SET;
             result.AddHardRule("Yüksek Bağımsız Dosya Oranı (TOPIC_SET)");
             return result;
        }

        // Kural 3: Derleme Çıktıları (Artifact)
        // Eğer bin/obj varsa Topic puanı geçersiz kıl (Eğitim setlerinde genellikle bin olmaz).
        // İSTİSNA: Klasör ismi açıkça eğitim belirtiyorsa (learn/stuff gibi) puanı sıfırlama.
        string[] topicHints = { "learn", "stuff", "tutorial", "exercise", "konu", "ders", "ornek", "notlar", "study", "training" };
        bool hasTopicHint = topicHints.Any(hint => features.DirectoryName.Contains(hint, StringComparison.OrdinalIgnoreCase));

        if (features.HasArtifactDirs && !hasTopicHint)
        {
            result.TopicSetScore = 0;
            result.AddHardRule("Kural 3: Derleme Çıktısı Mevcut (Topic Puanı Sıfırlama)");
        }

        // 5. Final Sınıflandırma Mantığı (Thresholds)
        // Konu tespiti artık projelere göre daha öncelikli.
        
        if (result.TopicSetScore >= 60)
        {
            result.Classification = ClassificationType.TOPIC_SET;
        }
        else if (result.ProjectScore >= 70)
        {
            result.Classification = ClassificationType.VALID_PROJECT;
        }
        else if (result.ProjectScore >= 30 && result.TopicSetScore >= 30)
        {
            result.Classification = ClassificationType.MIXED_COLLECTION;
        }
        else
        {
            result.Classification = ClassificationType.UNKNOWN;
        }

        return result;
    }

    // Tüm tarama bittikten sonra uygulanacak küresel kurallar
    public void ApplyGlobalRules(List<ClassificationResult> allResults)
    {
        var validProjects = allResults.Where(r => r.Classification == ClassificationType.VALID_PROJECT).ToList();

        foreach (var parent in validProjects)
        {
            // Kural 1: Kapsayıcı Klasör (Container Rejection)
            // Eğer bir klasörün altında başka projeler varsa, o klasör bir projenin kökü olamaz.
            bool hasChildProject = validProjects.Any(child => 
                child != parent && 
                child.FullPath.StartsWith(parent.FullPath + Path.DirectorySeparatorChar));

            if (hasChildProject)
            {
                parent.Classification = ClassificationType.MIXED_COLLECTION;
                parent.ProjectScore = 0;
                parent.AddHardRule("Kural 1: Kapsayıcı Klasör (Alt Projeler Mevcut)");
            }
        }
    }
}
