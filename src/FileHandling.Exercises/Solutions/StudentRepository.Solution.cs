#if SOLUTIONS
namespace FileHandling.Exercises;

public class StudentRepository
{
    private readonly string _path;
    private readonly List<Student> _students = new();

    public StudentRepository(string path)
    {
        _path = path;
        if (!File.Exists(path))
            return;

        foreach (string line in File.ReadAllLines(path))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;
            string[] p = line.Split(',');
            _students.Add(new Student(p[0], int.Parse(p[1])));
        }
    }

    public IReadOnlyList<Student> GetAll() => _students;

    public void Add(Student student)
    {
        _students.Add(student);
        Save();
    }

    public bool Remove(string name)
    {
        var match = _students.FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (match is null)
            return false;
        _students.Remove(match);
        Save();
        return true;
    }

    private void Save()
    {
        File.WriteAllLines(_path, _students.Select(s => $"{s.Name},{s.Marks}"));
    }
}
#endif
