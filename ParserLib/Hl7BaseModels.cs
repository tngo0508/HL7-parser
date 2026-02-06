namespace ParserLib;

public class Hl7Segment
{
    public string Name { get; set; }
    public List<string> Fields { get; set; }

    public Hl7Segment()
    {
        Name = string.Empty;
        Fields = new List<string>();
    }
}

public class Hl7Message
{
    public string MessageType { get; set; }
    public List<Hl7Segment> Segments { get; set; }

    public Hl7Message()
    {
        MessageType = string.Empty;
        Segments = new List<Hl7Segment>();
    }
}
