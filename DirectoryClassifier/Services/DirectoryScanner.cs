using DirectoryClassifier.Models;

namespace DirectoryClassifier.Services;

// Dosya sistemini tarayan ana fonksiyon
public class DirectoryScanner
{
    private readonly SemanticAnalyzer _analyzer;
    private readonly HashSet<string> _visited = new();

    // Taranmayacak klasörler listesi
    private static readonly HashSet<string> ExcludedDirs = new(StringComparer.OrdinalIgnoreCase)
    {
        ".git", ".vs", ".idea", ".vscode", "bin", "obj", "node_modules", "packages"
    };

    public DirectoryScanner(SemanticAnalyzer analyzer)
    {
        _analyzer = analyzer;
    }

    public IEnumerable<DirectoryFeatures> Scan(string rootPath)
    {
        var root = new DirectoryInfo(rootPath);
        if (!root.Exists) yield break;

        var stack = new Stack<(DirectoryInfo Dir, int Depth)>();
        stack.Push((root, 0));

        while (stack.Count > 0)
        {
            var (activeDir, depth) = stack.Pop();
            
            // Sembolik link (symlink) döngülerini engellemek için gerçek yol takip
            string realPath;
            try 
            {
                var target = activeDir.ResolveLinkTarget(true);
                realPath = target?.FullName ?? activeDir.FullName;
            }
            catch { continue; }

            if (!_visited.Add(realPath)) continue;

            // Gizli veya yasaklı klasörleri atla (Nokta ile başlayanlar dahil)
            if (ExcludedDirs.Contains(activeDir.Name) || activeDir.Name.StartsWith("."))
            {
                 if (activeDir.FullName != root.FullName) continue;
            }

            DirectoryFeatures? features = null;
            try
            {
                features = ExtractFeatures(activeDir, root);
            }
            catch { }

            if (features != null)
            {
                // Derinlemesine içerik analizi yap
                _analyzer.Analyze(activeDir.FullName, features);
                yield return features;
            }

            // Alt dizinleri yığına ekle (DFS tarayıcı)
            try
            {
                foreach (var sub in activeDir.GetDirectories())
                {
                    stack.Push((sub, depth + 1));
                }
            }
            catch { }
        }
    }

    private DirectoryFeatures ExtractFeatures(DirectoryInfo dir, DirectoryInfo root)
    {
        var files = dir.GetFiles();
        var subs = dir.GetDirectories();

        return new DirectoryFeatures
        {
            FullPath = dir.FullName,
            DirectoryName = dir.Name,
            DepthFromRoot = CalculateDepth(dir.FullName, root.FullName),
            TotalFileCount = files.Length,
            CsFileCount = files.Count(f => f.Extension.Equals(".cs", StringComparison.OrdinalIgnoreCase)),
            
            // Yapısal dosyalar
            HasSln = files.Any(f => f.Extension.Equals(".sln", StringComparison.OrdinalIgnoreCase)),
            HasCsproj = files.Any(f => f.Extension.Equals(".csproj", StringComparison.OrdinalIgnoreCase)),
            HasPackageJson = files.Any(f => f.Name.Equals("package.json", StringComparison.OrdinalIgnoreCase)),
            HasPomXml = files.Any(f => f.Name.Equals("pom.xml", StringComparison.OrdinalIgnoreCase)),
            HasGoMod = files.Any(f => f.Name.Equals("go.mod", StringComparison.OrdinalIgnoreCase)),
            
            // Ayar ve metadata dosyaları
            HasConfigFiles = files.Any(f => 
                f.Extension.Equals(".json", StringComparison.OrdinalIgnoreCase) ||
                f.Extension.Equals(".config", StringComparison.OrdinalIgnoreCase) ||
                f.Extension.Equals(".xml", StringComparison.OrdinalIgnoreCase) ||
                f.Extension.Equals(".yaml", StringComparison.OrdinalIgnoreCase) ||
                f.Extension.Equals(".env", StringComparison.OrdinalIgnoreCase)),
            
            HasProgramEntry = files.Any(f => f.Name.Equals("Program.cs", StringComparison.OrdinalIgnoreCase)),
            
            // Derleme çıktıları ve bağımlılık klasörleri
            HasArtifactDirs = subs.Any(d => 
                d.Name.Equals("bin", StringComparison.OrdinalIgnoreCase) ||
                d.Name.Equals("obj", StringComparison.OrdinalIgnoreCase) ||
                d.Name.Equals("Properties", StringComparison.OrdinalIgnoreCase) ||
                d.Name.Equals("node_modules", StringComparison.OrdinalIgnoreCase))
        };
    }

    private int CalculateDepth(string path, string root)
    {
        if (path == root) return 0;
        return path.Length > root.Length ? path.Substring(root.Length).Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries).Length : 0;
    }
}
