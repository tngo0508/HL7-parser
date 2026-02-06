using ParserLib;

namespace HL7_parser;

class Program
{
    static void Main(string[] args)
    {
        // Raw HL7 message
        string rawMessage = @"MSH|^~\&|IA PHIMS Stage^2.16.840.1.114222.4.3.3.5.1.2^ISO|IA Public Health Lab^2.16.840.1.114222.4.1.10411^ISO|IA.DOH.IDSS^2.16.840.1.114222.4.3.3.19^ISO|IA DOH^2.16.840.1.114222.4.1.3650^ISO|201203142359||ORU^R01^ORU_R01|2.16.840.1.114222.4.3.3.5.1.220120314235954.325|T|2.5.1|||AL|NE|USA||||PHLabReport-Ack^^2.16.840.1.113883.9.10^ISO
SFT|Orion Health^L|2.4.3.52854|Rhapsody|2.4.3.52854||20070725111624
PID|1||14^^^IA PHIMS Stage&2.16.840.1.114222.4.3.3.5.1.2&ISO^PI^IA Public Health Lab&2.16.840.1.114222.4.1.10411&ISO||Finn^Huckleberry^^^^^L||19630815|M||21063^White^CDCREC^^^^04/24/2007~1002-5^American Indian or Alaska Native^CDCREC^^^^04/24/2007|721 SPRING STREET^^GRINNELL^IA^50112^USA^H|||||M^Married^HL70002^^^^2.5.1||||||H^Hispanic or Latino^HL70189^^^^2.5.1
ORC|RE||986^IA PHIMS Stage^2.16.840.1.114222.4.3.3.5.1.2^ISO||A|||||||^SAWYER TOM MD^^^^^^^^L|||||||||MISSOURI DEPARTMENT OF HEALTH LABORATORY - MISSOURI DEPARTMENT OF HEALTH LABORATORY^L|307 W MCCARTY ST^^JEFFERSON CITY^MO^65101^USA^B|^WPN^PH^^1^^5555555
OBR|1||986^IA PHIMS Stage^2.16.840.1.114222.4.3.3.5.1.2^ISO|625-4^Bacteria identified in Stool by Culture^LN^^^^2.33^^Enteric Culture|||20120301|||||||||^SAWYER TOM MD^^^^^^^^L||||||201203140957|||P
NTE|1|L|Enteric culture includes testing for Salmonella, Shigella, Campylobacter, Yersinia, E.coli O157:H7 \T\ other STECs, and Aeromonas|RE^Remark^HL70364^^^^2.5.1
OBX|1|CWE|625-4^Bacteria identified in Stool by Culture^LN^^^^2.33^^result1|1|27268008^ Salmonella^SCT^^^^20090731^^Salmonella species|||A^A^HL70078^^^^2.5|||P|||20120301|||^^^^^^^^ Bacterial Culture||201203140957||||State Hygienic Laboratory^L^^^^IA Public Health Lab&2.16.840.1.114222.4.1.10411&ISO^FI^^^16D0648109|State Hygienic Laboratory^UI Research Park - Coralville^Iowa City^IA^52242-5002^USA^B^^19103|^Atchison^Christopher^^^^^^^L
SPM|1|^2012999999&IA PHIMS Stage&2.16.840.1.114222.4.3.3.5.1.2&ISO||119339001^Stool specimen (specimen)^SCT^SL^Stool^L^20090731^v unknown|||||||P^Patient^HL70369^^^^2.5.1||||||20120301|201203061451";

        try
        {
            Console.WriteLine("=== HL7 Message Parser ===\n");

            var parser = new Hl7Parser();
            var message = parser.Parse(rawMessage);

            Console.WriteLine($"Message Type: {message.MessageType}");
            Console.WriteLine($"Total Segments: {message.Segments.Count}\n");

            // Display all segments
            Console.WriteLine("=== Segments Overview ===");
            foreach (var segment in message.Segments)
            {
                Console.WriteLine($"{segment.Name} - {segment.Fields.Count} fields");
            }

            // Display detailed information for key segments
            Console.WriteLine("\n=== MSH Segment (Message Header) ===");
            var msh = message.Segments.FirstOrDefault(s => s.Name == "MSH");
            if (msh != null)
            {
                Console.WriteLine($"  Sending Application: {GetField(msh, 2)}");
                Console.WriteLine($"  Sending Facility: {GetField(msh, 3)}");
                Console.WriteLine($"  Receiving Application: {GetField(msh, 4)}");
                Console.WriteLine($"  Receiving Facility: {GetField(msh, 5)}");
                Console.WriteLine($"  Message Date/Time: {GetField(msh, 6)}");
                Console.WriteLine($"  Message Type: {GetField(msh, 8)}");
                Console.WriteLine($"  Message Control ID: {GetField(msh, 9)}");
                Console.WriteLine($"  Version ID: {GetField(msh, 11)}");
            }

            Console.WriteLine("\n=== PID Segment (Patient Identification) ===");
            var pid = message.Segments.FirstOrDefault(s => s.Name == "PID");
            if (pid != null)
            {
                Console.WriteLine($"  Patient ID: {GetField(pid, 2)}");
                Console.WriteLine($"  Patient Name: {GetField(pid, 4)}");
                Console.WriteLine($"  Date of Birth: {GetField(pid, 6)}");
                Console.WriteLine($"  Sex: {GetField(pid, 7)}");
                Console.WriteLine($"  Race: {GetField(pid, 9)}");
                Console.WriteLine($"  Address: {GetField(pid, 10)}");
                Console.WriteLine($"  Marital Status: {GetField(pid, 15)}");
                Console.WriteLine($"  Ethnicity: {GetField(pid, 21)}");
            }

            Console.WriteLine("\n=== OBR Segment (Observation Request) ===");
            var obr = message.Segments.FirstOrDefault(s => s.Name == "OBR");
            if (obr != null)
            {
                Console.WriteLine($"  Set ID: {GetField(obr, 0)}");
                Console.WriteLine($"  Placer Order Number: {GetField(obr, 1)}");
                Console.WriteLine($"  Filler Order Number: {GetField(obr, 2)}");
                Console.WriteLine($"  Universal Service ID: {GetField(obr, 3)}");
                Console.WriteLine($"  Observation Date/Time: {GetField(obr, 6)}");
                Console.WriteLine($"  Ordering Provider: {GetField(obr, 15)}");
                Console.WriteLine($"  Results Date/Time: {GetField(obr, 21)}");
                Console.WriteLine($"  Result Status: {GetField(obr, 24)}");
            }

            Console.WriteLine("\n=== OBX Segment (Observation Result) ===");
            var obx = message.Segments.FirstOrDefault(s => s.Name == "OBX");
            if (obx != null)
            {
                Console.WriteLine($"  Set ID: {GetField(obx, 0)}");
                Console.WriteLine($"  Value Type: {GetField(obx, 1)}");
                Console.WriteLine($"  Observation Identifier: {GetField(obx, 2)}");
                Console.WriteLine($"  Sub-ID: {GetField(obx, 3)}");
                Console.WriteLine($"  Observation Value: {GetField(obx, 4)}");
                Console.WriteLine($"  Abnormal Flags: {GetField(obx, 7)}");
                Console.WriteLine($"  Observation Result Status: {GetField(obx, 10)}");
                Console.WriteLine($"  Date/Time of Observation: {GetField(obx, 13)}");
                Console.WriteLine($"  Producer's ID: {GetField(obx, 22)}");
                Console.WriteLine($"  Responsible Observer: {GetField(obx, 24)}");
            }

            Console.WriteLine("\n=== SPM Segment (Specimen) ===");
            var spm = message.Segments.FirstOrDefault(s => s.Name == "SPM");
            if (spm != null)
            {
                Console.WriteLine($"  Set ID: {GetField(spm, 0)}");
                Console.WriteLine($"  Specimen ID: {GetField(spm, 1)}");
                Console.WriteLine($"  Specimen Type: {GetField(spm, 3)}");
                Console.WriteLine($"  Specimen Source Site: {GetField(spm, 7)}");
                Console.WriteLine($"  Specimen Role: {GetField(spm, 10)}");
                Console.WriteLine($"  Specimen Collection Date/Time: {GetField(spm, 16)}");
                Console.WriteLine($"  Specimen Received Date/Time: {GetField(spm, 17)}");
            }

            Console.WriteLine("\n=== Parsing completed successfully ===");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error parsing HL7 message: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }

    private static string GetField(Hl7Segment segment, int index)
    {
        if (segment.Fields.Count > index)
        {
            return segment.Fields[index];
        }
        return string.Empty;
    }
}
