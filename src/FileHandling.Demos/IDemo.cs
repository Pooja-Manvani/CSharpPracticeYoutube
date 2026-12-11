namespace FileHandling.Demos;

/// <summary>One runnable example from the video.</summary>
public interface IDemo
{
    string Title { get; }
    void Run();
}
