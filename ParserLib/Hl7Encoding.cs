namespace ParserLib;

public class Hl7Encoding
{
    public char FieldSeparator { get; set; }
    public char ComponentSeparator { get; set; }
    public char RepetitionSeparator { get; set; }
    public char EscapeCharacter { get; set; }
    public char SubComponentSeparator { get; set; }

    public Hl7Encoding()
    {
        FieldSeparator = '|';
        ComponentSeparator = '^';
        RepetitionSeparator = '~';
        EscapeCharacter = '\\';
        SubComponentSeparator = '&';
    }

    public Hl7Encoding(string encodingCharacters)
    {
        if (string.IsNullOrEmpty(encodingCharacters) || encodingCharacters.Length < 4)
        {
            throw new ArgumentException("Encoding characters must be at least 4 characters long", nameof(encodingCharacters));
        }

        FieldSeparator = '|';
        ComponentSeparator = encodingCharacters[0];
        RepetitionSeparator = encodingCharacters[1];
        EscapeCharacter = encodingCharacters[2];
        SubComponentSeparator = encodingCharacters[3];
    }

    public string GetEncodingCharacters()
    {
        return $"{ComponentSeparator}{RepetitionSeparator}{EscapeCharacter}{SubComponentSeparator}";
    }

    public static Hl7Encoding Default => new Hl7Encoding();
}