namespace ParserLib;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public class Hl7SegmentAttribute : Attribute
{
    public string Name { get; set; }
    public bool IsRequired { get; set; }

    public Hl7SegmentAttribute(string name)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        IsRequired = false;
    }
}

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public class Hl7ElementAttribute : Attribute
{
    public int Sequence { get; set; }
    public string Name { get; set; }
    public string DataType { get; set; }
    public bool IsRequired { get; set; }
    public int MaxLength { get; set; }

    public Hl7ElementAttribute(int sequence)
    {
        Sequence = sequence;
        Name = string.Empty;
        DataType = string.Empty;
        IsRequired = false;
        MaxLength = 0;
    }
}
