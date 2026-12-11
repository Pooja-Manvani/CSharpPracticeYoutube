namespace FileHandling.Demos.Demos;

/// <summary>Video chapter: BinaryWriter and BinaryReader — compact values, same order in and out.</summary>
public class BinaryWriterReaderDemo : IDemo
{
    public string Title => "BinaryWriter & BinaryReader: a tiny game save";

    public void Run()
    {
        using (var bw = new BinaryWriter(File.Create("player.dat")))
        {
            bw.Write("Ravi");     // string (length-prefixed) -> 1 + 4 bytes
            bw.Write(25);         // int    -> 4 bytes
            bw.Write(72.5);       // double -> 8 bytes
            bw.Write(true);       // bool   -> 1 byte
        }

        byte[] raw = File.ReadAllBytes("player.dat");
        Console.WriteLine($"player.dat is {raw.Length} bytes: {Convert.ToHexString(raw)}");

        using (var br = new BinaryReader(File.OpenRead("player.dat")))
        {
            string name  = br.ReadString();   // same order!
            int    level = br.ReadInt32();
            double score = br.ReadDouble();
            bool   alive = br.ReadBoolean();

            Console.WriteLine($"{name} L{level} {score} {alive}");
        }

        // What happens if you read in the wrong order?
        using (var br = new BinaryReader(File.OpenRead("player.dat")))
        {
            int wrong = br.ReadInt32();        // reads the string's bytes as a number!
            Console.WriteLine($"Reading an int first gives garbage: {wrong}");
        }
    }
}
