using System.Text;

namespace FileHandling.Demos.Demos;

/// <summary>Video chapters: What is a Stream + FileStream Class — raw bytes, full control.</summary>
public class FileStreamDemo : IDemo
{
    public string Title => "FileStream: bytes, FileMode, FileAccess, Position and Seek";

    public void Run()
    {
        string path = "notes.bin";

        // 1. Write raw bytes
        using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
        {
            byte[] data = Encoding.UTF8.GetBytes("Hello FileStream");
            fs.Write(data, 0, data.Length);
            Console.WriteLine($"Wrote {data.Length} bytes: {Convert.ToHexString(data)}");
        }   // file closed here automatically

        // 2. Read the bytes back
        using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
        {
            byte[] buffer = new byte[fs.Length];
            fs.Read(buffer, 0, buffer.Length);
            Console.WriteLine($"Read back: {Encoding.UTF8.GetString(buffer)}");
        }

        // 3. The position is a cursor — Seek() jumps to any byte
        using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
        {
            fs.Seek(6, SeekOrigin.Begin);
            int b = fs.ReadByte();
            Console.WriteLine($"Byte at index 6 is '{(char)b}', Position is now {fs.Position}");
        }

        // 4. FileMode.CreateNew refuses to overwrite an existing file
        try
        {
            using var fs = new FileStream(path, FileMode.CreateNew);
        }
        catch (IOException)
        {
            Console.WriteLine("FileMode.CreateNew threw IOException because notes.bin already exists.");
        }

        // 5. FileMode.Append adds to the end
        using (var fs = new FileStream(path, FileMode.Append, FileAccess.Write))
        {
            byte[] more = Encoding.UTF8.GetBytes("!");
            fs.Write(more, 0, more.Length);
        }
        Console.WriteLine($"After Append: {File.ReadAllText(path)}");
    }
}
