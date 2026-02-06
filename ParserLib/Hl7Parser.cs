namespace ParserLib;

public class Hl7Parser
{
    /// <summary>
    /// Parses a raw HL7 message string into an Hl7Message object
    /// </summary>
    public Hl7Message Parse(string rawMessage)
    {
        if (string.IsNullOrWhiteSpace(rawMessage))
            throw new ArgumentException("Message cannot be null or empty", nameof(rawMessage));

        var message = new Hl7Message();

        // Split message into segments (HL7 uses \r or \n as segment separators)
        var segmentLines = rawMessage.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        if (segmentLines.Length == 0)
            throw new ArgumentException("Message contains no segments", nameof(rawMessage));

        // First segment must be MSH
        if (!segmentLines[0].StartsWith(Hl7Templates.SegmentMSH))
            throw new ArgumentException("Message must start with MSH segment", nameof(rawMessage));

        // Extract encoding from MSH segment
        var encoding = ExtractEncoding(segmentLines[0]);

        // Parse all segments
        foreach (var line in segmentLines)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var segment = ParseSegment(line, encoding);
            message.Segments.Add(segment);
        }

        // Extract message type from MSH-9
        if (message.Segments.Count > 0)
        {
            var mshSegment = message.Segments[0];
            if (mshSegment.Fields.Count >= Hl7Templates.MshFields.MessageType)
            {
                var messageTypeField = mshSegment.Fields[Hl7Templates.MshFields.MessageType - 1];
                // Message type is usually in format "ADT^A01", we take the first component
                var messageTypeParts = messageTypeField.Split(encoding.ComponentSeparator);
                message.MessageType = messageTypeParts.Length > 0 ? messageTypeParts[0] : string.Empty;
            }
        }

        return message;
    }

    /// <summary>
    /// Extracts encoding characters from the MSH segment
    /// </summary>
    private Hl7Encoding ExtractEncoding(string mshSegment)
    {
        if (string.IsNullOrEmpty(mshSegment) || mshSegment.Length < 8)
            return Hl7Encoding.Default;

        // MSH segment structure: MSH|^~\&|...
        // Position 3 is the field separator (|)
        // Positions 4-7 are the encoding characters (^~\&)
        if (mshSegment.Length >= 8)
        {
            string encodingChars = mshSegment.Substring(4, 4);
            return new Hl7Encoding(encodingChars);
        }

        return Hl7Encoding.Default;
    }

    /// <summary>
    /// Parses a single segment line into an Hl7Segment object
    /// </summary>
    private Hl7Segment ParseSegment(string segmentLine, Hl7Encoding encoding)
    {
        var segment = new Hl7Segment();

        if (string.IsNullOrWhiteSpace(segmentLine))
            return segment;

        // Extract segment name (first 3 characters)
        segment.Name = segmentLine.Length >= 3 ? segmentLine.Substring(0, 3) : segmentLine;

        // Special handling for MSH segment
        if (segment.Name == Hl7Templates.SegmentMSH)
        {
            // MSH segment has special structure: MSH|^~\&|field3|field4|...
            // Field 1 is the field separator itself
            segment.Fields.Add(encoding.FieldSeparator.ToString());

            // Field 2 is the encoding characters
            if (segmentLine.Length > 4)
            {
                segment.Fields.Add(segmentLine.Substring(4, 4));

                // Remaining fields after position 8
                if (segmentLine.Length > 8)
                {
                    var remainingFields = segmentLine.Substring(9).Split(encoding.FieldSeparator);
                    segment.Fields.AddRange(remainingFields);
                }
            }
        }
        else
        {
            // Regular segment: split by field separator after segment name
            if (segmentLine.Length > 3)
            {
                var fieldData = segmentLine.Substring(4); // Skip "XXX|"
                var fields = fieldData.Split(encoding.FieldSeparator);
                segment.Fields.AddRange(fields);
            }
        }

        return segment;
    }
}
