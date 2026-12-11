namespace FileHandling.Exercises.Tests;

public class StudentRepositoryTests : IDisposable
{
    private readonly TempFolder _tmp = new();
    public void Dispose() => _tmp.Dispose();

    [Fact]
    public void Ex10_NewRepository_WithNoFile_IsEmpty()
    {
        var repo = new StudentRepository(_tmp.File("students.csv"));

        Assert.Empty(repo.GetAll());
    }

    [Fact]
    public void Ex10_Add_SavesToCsvImmediately()
    {
        string path = _tmp.File("students.csv");
        var repo = new StudentRepository(path);

        repo.Add(new Student("Asha", 91));
        repo.Add(new Student("Ravi", 78));

        Assert.Equal(new[] { "Asha,91", "Ravi,78" }, File.ReadAllLines(path));
    }

    [Fact]
    public void Ex10_NewRepository_LoadsExistingFile()
    {
        string path = _tmp.File("students.csv");
        File.WriteAllLines(path, new[] { "Asha,91", "Meera,85" });

        var repo = new StudentRepository(path);

        Assert.Equal(new[] { new Student("Asha", 91), new Student("Meera", 85) }, repo.GetAll());
    }

    [Fact]
    public void Ex10_Remove_IsCaseInsensitiveAndSaves()
    {
        string path = _tmp.File("students.csv");
        var repo = new StudentRepository(path);
        repo.Add(new Student("Asha", 91));
        repo.Add(new Student("Ravi", 78));

        bool removed = repo.Remove("ravi");

        Assert.True(removed);
        Assert.Equal(new[] { "Asha,91" }, File.ReadAllLines(path));
    }

    [Fact]
    public void Ex10_Remove_UnknownNameReturnsFalse()
    {
        var repo = new StudentRepository(_tmp.File("students.csv"));
        repo.Add(new Student("Asha", 91));

        Assert.False(repo.Remove("Nobody"));
        Assert.Single(repo.GetAll());
    }

    [Fact]
    public void Ex10_DataSurvivesARestart()
    {
        string path = _tmp.File("students.csv");
        var first = new StudentRepository(path);
        first.Add(new Student("Asha", 91));
        first.Add(new Student("Ravi", 78));
        first.Remove("Asha");

        var afterRestart = new StudentRepository(path);   // like closing and reopening the app

        Assert.Equal(new[] { new Student("Ravi", 78) }, afterRestart.GetAll());
    }
}
