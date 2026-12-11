#if !SOLUTIONS
namespace FileHandling.Exercises;

/// <summary>
/// Exercise 10 — Mini project (the practice task from the end of the video).
/// A list of students that is saved to a CSV file after every change,
/// and loaded again when a new repository is created for the same file.
/// File format: one student per line, <c>Name,Marks</c>.
/// </summary>
public class StudentRepository
{
    private readonly string _path;
    private readonly List<Student> _students = new();

    public StudentRepository(string path)
    {
        _path = path;
        // TODO: if the file exists, load every line into _students
        throw new NotImplementedException();
    }

    /// <summary>All students, in the order they were added.</summary>
    public IReadOnlyList<Student> GetAll() => _students;

    /// <summary>Add a student and save the file.</summary>
    public void Add(Student student)
    {
        // TODO: add to the list, then call Save()
        throw new NotImplementedException();
    }

    /// <summary>
    /// Remove the student with this name (case-insensitive) and save the file.
    /// Return true if a student was removed, false if no student had that name.
    /// </summary>
    public bool Remove(string name)
    {
        // TODO: find the student, remove it, Save(), return true/false
        throw new NotImplementedException();
    }

    private void Save()
    {
        // TODO: write every student as "Name,Marks" with File.WriteAllLines
        throw new NotImplementedException();
    }
}
#endif
