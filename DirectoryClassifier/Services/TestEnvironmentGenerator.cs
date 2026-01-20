using System.Text;
using DirectoryClassifier.Models;

namespace DirectoryClassifier.Services;

public static class TestEnvironmentGenerator
{
    public static void Generate(string rootPath)
    {
        Console.WriteLine($"Generating test environment at: {rootPath}");
        if (Directory.Exists(rootPath)) Directory.Delete(rootPath, true);
        Directory.CreateDirectory(rootPath);

        // 1. Container Rejection Test
        // Structure:
        // RepoRoot/ (Should be MIXED)
        //   ProjectA/ (VALID)
        //     Program.cs
        //     ProjectA.csproj
        //   ProjectB/ (VALID)
        //     Main.cs
        //     ProjectB.sln
        var container = Path.Combine(rootPath, "ContainerRoot");
        Directory.CreateDirectory(container);
        File.WriteAllText(Path.Combine(container, "Container.sln"), "");
        
        CreateProject(Path.Combine(container, "ProjectA"), "ProjectA.csproj", true);
        File.WriteAllText(Path.Combine(container, "ProjectA", "appsettings.json"), "{}");

        CreateProject(Path.Combine(container, "ProjectB"), "ProjectB.sln", true, "Main.cs");
        File.WriteAllText(Path.Combine(container, "ProjectB", "web.config"), "<xml/>");

        // 2. Entropy / Metadata Rule Test
        // PureCode/ (Should be TOPIC)
        //   files...
        var pureCode = Path.Combine(rootPath, "PureCodeTopic");
        Directory.CreateDirectory(pureCode);
        File.WriteAllText(Path.Combine(pureCode, "Algo1.cs"), "using System; class Algo1 {}");
        File.WriteAllText(Path.Combine(pureCode, "Algo2.cs"), "using System; class Algo2 {}");
        // No config files

        // 3. Name Symmetry Test
        // Arrays/ (Should be TOPIC)
        //   Arrays_1.cs
        //   Arrays_2.cs
        var symmetry = Path.Combine(rootPath, "Arrays");
        Directory.CreateDirectory(symmetry);
        File.WriteAllText(Path.Combine(symmetry, "Arrays_Intro.cs"), "class Arrays_Intro {}");
        File.WriteAllText(Path.Combine(symmetry, "Arrays_Demo.cs"), "class Arrays_Demo {}");
        File.WriteAllText(Path.Combine(symmetry, "Arrays_Test.cs"), "class Arrays_Test {}");

        // 4. Artifact Presence Test
        // DirtyProject/ (Should be VALID_PROJECT)
        var dirty = Path.Combine(rootPath, "DirtyProject");
        CreateProject(dirty, "Dirty.csproj", true);
        Directory.CreateDirectory(Path.Combine(dirty, "bin"));
        Directory.CreateDirectory(Path.Combine(dirty, "obj"));
        File.WriteAllText(Path.Combine(dirty, "appsettings.json"), "{ \"test\": true }");

        // 5. Unknown / Ambiguous
        // RandomFiles/
        //   notes.txt
        //   image.png
        var random = Path.Combine(rootPath, "RandomFiles");
        Directory.CreateDirectory(random);
        File.WriteAllText(Path.Combine(random, "notes.txt"), "hello world");

        Console.WriteLine("Test environment generation complete.");
    }

    private static void CreateProject(string path, string projFile, bool hasProgram = false, string entryName = "Program.cs")
    {
        Directory.CreateDirectory(path);
        File.WriteAllText(Path.Combine(path, projFile), "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        
        if (hasProgram)
        {
            File.WriteAllText(Path.Combine(path, entryName), "using System; class Program { static void Main(string[] args) {} }");
        }
    }
}
