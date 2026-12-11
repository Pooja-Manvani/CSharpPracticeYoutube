namespace FileHandling.Exercises.Tests;

public class FileExercisesTests : IDisposable
{
    private readonly TempFolder _tmp = new();
    public void Dispose() => _tmp.Dispose();

    // ---------- Exercise 1: CountLines ----------
    [Fact]
    public void Ex01_CountLines_CountsEveryLine()
    {
        string path = _tmp.File("diary.txt");
        File.WriteAllLines(path, new[] { "Day 1", "Day 2", "Day 3" });

        Assert.Equal(3, FileExercises.CountLines(path));
    }

    [Fact]
    public void Ex01_CountLines_EmptyFileHasZeroLines()
    {
        string path = _tmp.File("empty.txt");
        File.WriteAllText(path, "");

        Assert.Equal(0, FileExercises.CountLines(path));
    }

    // ---------- Exercise 2: AppendLine ----------
    [Fact]
    public void Ex02_AppendLine_CreatesFileWhenMissing()
    {
        string path = _tmp.File("log.txt");

        FileExercises.AppendLine(path, "Started");

        Assert.Equal(new[] { "Started" }, File.ReadAllLines(path));
    }

    [Fact]
    public void Ex02_AppendLine_KeepsExistingLines()
    {
        string path = _tmp.File("log.txt");
        File.WriteAllLines(path, new[] { "One" });

        FileExercises.AppendLine(path, "Two");
        FileExercises.AppendLine(path, "Three");

        Assert.Equal(new[] { "One", "Two", "Three" }, File.ReadAllLines(path));
    }

    // ---------- Exercise 3: CopyAsUppercase ----------
    [Fact]
    public void Ex03_CopyAsUppercase_WritesUppercaseAndReturnsLength()
    {
        string src = _tmp.File("in.txt"), dest = _tmp.File("out.txt");
        File.WriteAllText(src, "Hello File!");

        int written = FileExercises.CopyAsUppercase(src, dest);

        Assert.Equal("HELLO FILE!", File.ReadAllText(dest));
        Assert.Equal(11, written);
        Assert.Equal("Hello File!", File.ReadAllText(src));   // source untouched
    }

    // ---------- Exercise 4: SaveScores / LoadScores ----------
    [Fact]
    public void Ex04_SaveScores_UsesNameEqualsScoreFormat()
    {
        string path = _tmp.File("scores.txt");

        FileExercises.SaveScores(path, new Dictionary<string, int> { ["Asha"] = 91 });

        Assert.Equal(new[] { "Asha=91" }, File.ReadAllLines(path));
    }

    [Fact]
    public void Ex04_SaveThenLoad_RoundTrips()
    {
        string path = _tmp.File("scores.txt");
        var scores = new Dictionary<string, int> { ["Asha"] = 91, ["Ravi"] = 78, ["Meera"] = 85 };

        FileExercises.SaveScores(path, scores);
        var loaded = FileExercises.LoadScores(path);

        Assert.Equal(scores, loaded);
    }

    [Fact]
    public void Ex04_LoadScores_MissingFileGivesEmptyDictionary()
    {
        Assert.Empty(FileExercises.LoadScores(_tmp.File("nope.txt")));
    }

    [Fact]
    public void Ex04_LoadScores_SkipsBlankLines()
    {
        string path = _tmp.File("scores.txt");
        File.WriteAllLines(path, new[] { "Asha=91", "", "Ravi=78" });

        Assert.Equal(2, FileExercises.LoadScores(path).Count);
    }

    // ---------- Exercise 5: SaveSettings / LoadSettings ----------
    [Fact]
    public void Ex05_Settings_RoundTrip()
    {
        string path = _tmp.File("settings.dat");
        var settings = new GameSettings("Ravi", 80, true);

        FileExercises.SaveSettings(path, settings);

        Assert.Equal(settings, FileExercises.LoadSettings(path));
    }

    [Fact]
    public void Ex05_SaveSettings_IsBinaryInTheRightOrder()
    {
        string path = _tmp.File("settings.dat");

        FileExercises.SaveSettings(path, new GameSettings("Ravi", 25, true));

        // 1 length byte + "Ravi" + int 25 (4 bytes, little-endian) + bool (1 byte)
        Assert.Equal("045261766919000000" + "01", Convert.ToHexString(File.ReadAllBytes(path)));
    }

    // ---------- Exercise 6: BuildReport ----------
    [Fact]
    public void Ex06_BuildReport_HasHeaderRowsAndTotal()
    {
        string report = FileExercises.BuildReport(new[] { new Student("Asha", 91), new Student("Ravi", 78) });

        string[] lines = report.Split(Environment.NewLine);
        Assert.Equal("Name | Marks", lines[0]);
        Assert.Equal("Asha | 91", lines[1]);
        Assert.Equal("Ravi | 78", lines[2]);
        Assert.Equal("Total students: 2", lines[3]);
        Assert.EndsWith(Environment.NewLine, report);
    }

    [Fact]
    public void Ex06_BuildReport_EmptyList()
    {
        string expected = "Name | Marks" + Environment.NewLine + "Total students: 0" + Environment.NewLine;
        Assert.Equal(expected, FileExercises.BuildReport(Array.Empty<Student>()));
    }

    // ---------- Exercise 7: GetTotalSize ----------
    [Fact]
    public void Ex07_GetTotalSize_IncludesSubfoldersAndRespectsPattern()
    {
        File.WriteAllText(_tmp.File("a.txt"), "12345");                 // 5 bytes
        Directory.CreateDirectory(_tmp.File("Reports"));
        File.WriteAllText(_tmp.File(Path.Combine("Reports", "b.txt")), "123");   // 3 bytes
        File.WriteAllText(_tmp.File("image.png"), "ignored!");          // not *.txt

        Assert.Equal(8, FileExercises.GetTotalSize(_tmp.Path, "*.txt"));
    }

    // ---------- Exercise 8: FindLargestFile ----------
    [Fact]
    public void Ex08_FindLargestFile_ReturnsNameOfBiggestTopLevelFile()
    {
        File.WriteAllText(_tmp.File("small.txt"), "1");
        File.WriteAllText(_tmp.File("big.txt"), "1234567890");
        Directory.CreateDirectory(_tmp.File("sub"));
        File.WriteAllText(_tmp.File(Path.Combine("sub", "huge.txt")), new string('x', 1000));   // not top level

        Assert.Equal("big.txt", FileExercises.FindLargestFile(_tmp.Path));
    }

    [Fact]
    public void Ex08_FindLargestFile_EmptyFolderReturnsNull()
    {
        Assert.Null(FileExercises.FindLargestFile(_tmp.Path));
    }

    // ---------- Exercise 9: TryReadAllText ----------
    [Fact]
    public void Ex09_TryReadAllText_ReturnsContent()
    {
        string path = _tmp.File("hello.txt");
        File.WriteAllText(path, "Hello");

        Assert.Equal("Hello", FileExercises.TryReadAllText(path));
    }

    [Fact]
    public void Ex09_TryReadAllText_MissingFileReturnsNull()
    {
        Assert.Null(FileExercises.TryReadAllText(_tmp.File("missing.txt")));
    }

    [Fact]
    public void Ex09_TryReadAllText_MissingFolderReturnsNull()
    {
        Assert.Null(FileExercises.TryReadAllText(_tmp.File(Path.Combine("no-such-folder", "x.txt"))));
    }
}
