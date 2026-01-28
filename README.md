# C# Directory Classifier

This tool is an advanced classification system that automatically distinguishes between real software projects and educational materials, tutorials, or simple code snippets within large repositories.

## Key Features

- **Semantic Analysis:** Analyzes similarity between filenames, folder structures, and code content (Name Symmetry).
- **Polyglot Support:** Recognizes various ecosystems including C# (.csproj, .sln), JavaScript/Node.js (package.json), Java (pom.xml), and Go (go.mod).
- **Scoring System:** Evaluates folders based on specific criteria (project files, configurations, build artifacts) to determine their nature.
- **Smart Filtering:** Automatically excludes or de-prioritizes dependency and temporary folders like `node_modules`, `.git`, `bin`, and `obj`.
- **Global Rules:** Features container rejection logic that identifies "Mixed Collections" when a folder contains multiple sub-projects, ensuring only true roots are marked as projects.
- **Reporting:** Provides clean console output and generates detailed reports (Markdown/Text) in the `output` folder.

##  Classification Types

| Type | Description |
| :--- | :--- |
| **VALID_PROJECT** | A true project root. Contains files like `.csproj`, `.sln`, or `package.json`, and typically includes `bin/obj` or similar artifacts. |
| **TOPIC_SET** | Educational sets, workshops, or topic-based samples. Characterized by filenames mirroring the folder name (e.g., `Array_1.cs`, `Array_2.cs`). |
| **MIXED_COLLECTION** | A container folder that holds multiple sub-projects. |
| **UNKNOWN** | Unidentifiable or empty directories. |

##  How It Works

The system performs a two-stage analysis:

1.  **Directory Scanning:** Extracts features for each folder (file count, average size, presence of project files, Main method detections, etc.).
2.  **Scoring & Classification:**
    -   **Project Score:** Increases based on structural and configuration files.
    -   **Topic Score:** Increases based on name symmetry and independent file ratios.
    -   **Hard Rules:** Specific patterns (e.g., high name symmetry) will override scores and force a `TOPIC_SET` classification.

## 💻Installation & Usage

### Prerequisites
- .NET 8.0 SDK or later.

### Running the App
Navigate to the `DirectoryClassifier` folder and run:

```bash
dotnet run
```

The program will prompt you for the path to scan. Alternatively, you can provide the path as a command-line argument:

```bash
dotnet run -- "/path/to/your/projects"
```

### Outputs
Once finished, you can find the reports in the `DirectoryClassifier/output` folder:
-   `summary.txt`: General statistics and overview.
-   `full_report.md`: A detailed report showing the scoring breakdown for every directory.

## Project Structure

- `Services/`: Core logic services (Analyzer, Scanner, Classifier, Scorer).
- `Models/`: Data structures and classification models.
- `Program.cs`: Entry point and Dependency Injection configuration.

---
*This project is designed to help developers organize massive code archives and automatically detect the difference between a functional "software project" and "study notes".*
