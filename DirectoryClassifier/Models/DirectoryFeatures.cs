namespace DirectoryClassifier.Models;

// Bir dizinin özelliklerini ve işaretlerini tutan model
public class DirectoryFeatures
{
    public string FullPath { get; set; } = string.Empty;
    public string DirectoryName { get; set; } = string.Empty;
    public int DepthFromRoot { get; set; } // Kökten olan derinlik (örn. /Users/eyyupildem/.../Models/DirectoryFeatures.cs)

    // --- Yapısal İşaretler ---
    public bool HasSln { get; set; }
    public bool HasCsproj { get; set; }
    public bool HasPackageJson { get; set; }
    public bool HasPomXml { get; set; }
    public bool HasGoMod { get; set; }
    public bool HasProgramEntry { get; set; } // Program.cs gibi bir giriş noktası
    public bool HasConfigFiles { get; set; } // json, xml, config, yaml, env gibi ayar dosyaları
    public bool HasArtifactDirs { get; set; } // bin, obj, node_modules gibi çıktı klasörleri

    // --- Dosya değişkenleri  ---
    public int TotalFileCount { get; set; }
    public int CsFileCount { get; set; }
    public double AvgFileSize { get; set; } // Bayt cinsinden ortalama dosya boyutu
    public double SmallFileRatio { get; set; } // Küçük dosyaların oranı (örn. < 2KB)

    // --- Semantik değişkenler ---
    public double UsingCountAverage { get; set; } // Dosya başına düşen 'using' sayısı
    public bool HasMainMethod { get; set; } // İçerikte Main metodu bulundu mu?
    public double IndependentFilesRatio { get; set; } // Birbirinden bağımsız görünen dosya oranı
    public double TopicKeywordDensity { get; set; } // Klasör ismindeki anahtar kelimelerin yoğunluğu
    public double NameSimilarity { get; set; } // Dosya isimlerinin klasör ismiyle benzerliği (%)

    // Ekstra yardımcı değişkenler
    public bool HasWebFiles { get; set; } // html, css, js gibi web dosyaları
}
