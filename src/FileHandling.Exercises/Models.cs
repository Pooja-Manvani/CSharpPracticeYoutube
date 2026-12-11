namespace FileHandling.Exercises;

/// <summary>A student with a name and marks (used by several exercises).</summary>
public record Student(string Name, int Marks);

/// <summary>Game settings saved with BinaryWriter (exercise 5).</summary>
public record GameSettings(string PlayerName, int Volume, bool DarkMode);
