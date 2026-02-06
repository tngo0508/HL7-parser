using System.Reflection;

namespace ParserLib;

public static class Hl7Templates
{
    // Segment name constants
    public const string SegmentMSH = "MSH";
    public const string SegmentPID = "PID";
    public const string SegmentPV1 = "PV1";
    public const string SegmentOBX = "OBX";
    public const string SegmentORC = "ORC";
    public const string SegmentOBR = "OBR";
    public const string SegmentNTE = "NTE";
    public const string SegmentAL1 = "AL1";
    public const string SegmentDG1 = "DG1";

    // Message type constants
    public const string MessageTypeADT = "ADT";
    public const string MessageTypeORU = "ORU";
    public const string MessageTypeORM = "ORM";
    public const string MessageTypeSIU = "SIU";

    // MSH segment field positions
    public static class MshFields
    {
        public const int FieldSeparator = 1;
        public const int EncodingCharacters = 2;
        public const int SendingApplication = 3;
        public const int SendingFacility = 4;
        public const int ReceivingApplication = 5;
        public const int ReceivingFacility = 6;
        public const int DateTimeOfMessage = 7;
        public const int Security = 8;
        public const int MessageType = 9;
        public const int MessageControlId = 10;
        public const int ProcessingId = 11;
        public const int VersionId = 12;
    }

    // PID segment field positions
    public static class PidFields
    {
        public const int SetId = 1;
        public const int PatientId = 2;
        public const int PatientIdentifierList = 3;
        public const int AlternatePatientId = 4;
        public const int PatientName = 5;
        public const int MothersMaidenName = 6;
        public const int DateTimeOfBirth = 7;
        public const int AdministrativeSex = 8;
        public const int PatientAlias = 9;
        public const int Race = 10;
        public const int PatientAddress = 11;
    }

    /// <summary>
    /// Creates a new MSH segment with the specified encoding
    /// </summary>
    public static Hl7Segment CreateMshSegment(Hl7Encoding encoding)
    {
        if (encoding == null)
            throw new ArgumentNullException(nameof(encoding));

        var segment = new Hl7Segment
        {
            Name = SegmentMSH
        };

        segment.Fields.Add(encoding.FieldSeparator.ToString());
        segment.Fields.Add(encoding.GetEncodingCharacters());

        return segment;
    }

    /// <summary>
    /// Validates if a segment matches the expected structure defined by Hl7SegmentAttribute
    /// </summary>
    public static bool ValidateSegment(Hl7Segment segment, Type segmentType)
    {
        if (segment == null)
            throw new ArgumentNullException(nameof(segment));
        if (segmentType == null)
            throw new ArgumentNullException(nameof(segmentType));

        var attribute = segmentType.GetCustomAttribute<Hl7SegmentAttribute>();
        if (attribute == null)
            return false;

        return segment.Name == attribute.Name;
    }

    /// <summary>
    /// Gets a segment by name from the message
    /// </summary>
    public static Hl7Segment? GetSegment(Hl7Message message, string segmentName)
    {
        if (message == null)
            throw new ArgumentNullException(nameof(message));
        if (string.IsNullOrWhiteSpace(segmentName))
            throw new ArgumentException("Segment name cannot be null or empty", nameof(segmentName));

        return message.Segments.FirstOrDefault(s => s.Name == segmentName);
    }

    /// <summary>
    /// Gets a field value from a segment at the specified position (1-based index)
    /// </summary>
    public static string GetFieldValue(Hl7Segment segment, int fieldPosition)
    {
        if (segment == null)
            throw new ArgumentNullException(nameof(segment));
        if (fieldPosition < 1)
            throw new ArgumentOutOfRangeException(nameof(fieldPosition), "Field position must be greater than 0");

        // Convert to 0-based index
        int index = fieldPosition - 1;

        if (index >= segment.Fields.Count)
            return string.Empty;

        return segment.Fields[index];
    }
}
