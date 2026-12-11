#if !SOLUTIONS
namespace FileHandling.Exercises;

/// <summary>
/// Practice exercises. Replace each <c>throw new NotImplementedException()</c> with your code,
/// then run <c>dotnet test</c> until every test is green.
/// Stuck? Compare with Solutions/FileExercises.Solution.cs.
/// </summary>
public static class FileExercises
{
    /// <summary>
    /// Exercise 1 — StreamReader.
    /// Return how many lines the text file has. Read it line by line with a StreamReader
    /// (don't load the whole file with File.ReadAllLines).
    /// </summary>
    public static int CountLines(string path)
    {
        // TODO: open a StreamReader in a using block and count ReadLine() calls until it returns null
        throw new NotImplementedException();
    }

    /// <summary>
    /// Exercise 2 — StreamWriter (append).
    /// Add <paramref name="text"/> as a new line at the end of the file.
    /// Create the file if it doesn't exist. Existing lines must be kept.
    /// </summary>
    public static void AppendLine(string path, string text)
    {
        // TODO: new StreamWriter(path, append: true)
        throw new NotImplementedException();
    }

    /// <summary>
    /// Exercise 3 — File class.
    /// Read all text from <paramref name="sourcePath"/>, write it in UPPERCASE to
    /// <paramref name="destinationPath"/> (overwrite if it exists) and return the number of characters written.
    /// </summary>
    public static int CopyAsUppercase(string sourcePath, string destinationPath)
    {
        // TODO: File.ReadAllText + ToUpperInvariant + File.WriteAllText
        throw new NotImplementedException();
    }

    /// <summary>
    /// Exercise 4a — Save a Dictionary.
    /// Write one line per entry in the format <c>name=score</c>, e.g. <c>Asha=91</c>.
    /// </summary>
    public static void SaveScores(string path, Dictionary<string, int> scores)
    {
        // TODO: build the lines with LINQ Select and use File.WriteAllLines
        throw new NotImplementedException();
    }

    /// <summary>
    /// Exercise 4b — Load a Dictionary.
    /// Read the file written by <see cref="SaveScores"/> and rebuild the dictionary.
    /// Skip blank lines. Return an empty dictionary if the file doesn't exist.
    /// </summary>
    public static Dictionary<string, int> LoadScores(string path)
    {
        // TODO: File.Exists, File.ReadAllLines, Split('='), int.Parse
        throw new NotImplementedException();
    }

    /// <summary>
    /// Exercise 5a — BinaryWriter.
    /// Save the settings as binary: PlayerName (string), Volume (int), DarkMode (bool) — in that order.
    /// </summary>
    public static void SaveSettings(string path, GameSettings settings)
    {
        // TODO: using var bw = new BinaryWriter(File.Create(path)); bw.Write(...)
        throw new NotImplementedException();
    }

    /// <summary>
    /// Exercise 5b — BinaryReader.
    /// Read back the settings saved by <see cref="SaveSettings"/>. Remember: same order, same types!
    /// </summary>
    public static GameSettings LoadSettings(string path)
    {
        // TODO: using var br = new BinaryReader(File.OpenRead(path)); ReadString, ReadInt32, ReadBoolean
        throw new NotImplementedException();
    }

    /// <summary>
    /// Exercise 6 — StringWriter.
    /// Build this report in memory and return it as a string:
    /// <code>
    /// Name | Marks
    /// Asha | 91
    /// Ravi | 78
    /// Total students: 2
    /// </code>
    /// Each line ends with a new line (use WriteLine).
    /// </summary>
    public static string BuildReport(IEnumerable<Student> students)
    {
        // TODO: var sw = new StringWriter(); ... return sw.ToString();
        throw new NotImplementedException();
    }

    /// <summary>
    /// Exercise 7 — DirectoryInfo + FileInfo.
    /// Return the total size in bytes of all files matching <paramref name="searchPattern"/>
    /// in the folder AND all of its subfolders.
    /// </summary>
    public static long GetTotalSize(string folderPath, string searchPattern)
    {
        // TODO: new DirectoryInfo(folderPath).GetFiles(searchPattern, SearchOption.AllDirectories), sum Length
        throw new NotImplementedException();
    }

    /// <summary>
    /// Exercise 8 — DirectoryInfo.
    /// Return the name (not the full path) of the largest file directly inside the folder
    /// (top level only). Return null if the folder has no files.
    /// </summary>
    public static string? FindLargestFile(string folderPath)
    {
        // TODO: GetFiles(), OrderByDescending(f => f.Length), FirstOrDefault()
        throw new NotImplementedException();
    }

    /// <summary>
    /// Exercise 9 — Exception handling.
    /// Return the file's text, or null if the file OR its folder doesn't exist.
    /// Don't use File.Exists — catch the right exceptions instead.
    /// </summary>
    public static string? TryReadAllText(string path)
    {
        // TODO: try { ... } catch (FileNotFoundException) { ... } catch (DirectoryNotFoundException) { ... }
        throw new NotImplementedException();
    }
}
#endif
