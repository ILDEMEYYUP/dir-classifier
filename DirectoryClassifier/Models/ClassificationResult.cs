namespace DirectoryClassifier.Models;

// Sınıflandırma tiplerini belirten enum
public enum ClassificationType
{
    VALID_PROJECT,    // Geçerli bir yazılım projesi
    TOPIC_SET,        // Eğitim seti veya konu anlatımı klasörü
    MIXED_COLLECTION, // Karışık dosyaların bulunduğu klasör
    UNKNOWN           // Tanımlanamayan / Belirsiz
}

// Puanlama sistemindeki her bir katkıyı tutan kayıt
public record ScoreContribution(string Rule, int Score);

// sınıflandrıam sonucunu tutan son sınıf 
// sonuç değerini döndürmek için genel bir sınıf 
public class ClassificationResult
{
    public string FullPath { get; set; } = string.Empty;
    public ClassificationType Classification { get; set; } = ClassificationType.UNKNOWN;

    // Puanlar
    public int ProjectScore { get; set; }
    public int TopicSetScore { get; set; }

    // Mantıksal detaylar ve nedenler
    public List<ScoreContribution> ScoreDetails { get; set; } = new();
    public List<string> AppliedHardRules { get; set; } = new();
    public List<string> SemanticReasons { get; set; } = new();

    public void AddReason(string reason)
    {
        SemanticReasons.Add(reason);
    }

    public void AddHardRule(string ruleName)
    {
        AppliedHardRules.Add(ruleName);
    }

    public override string ToString()
    {
        return $"{Classification} | P:{ProjectScore} T:{TopicSetScore} | {Path.GetFileName(FullPath)}";
    }
}
