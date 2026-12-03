namespace HillerødSejklubLib
{
    public class Measurement
    {
        public int Length { get; set; }
        public int Width { get; set; }
        public int Weight { get; set; }

        Measurement(int length, int width, int weight)
        {
            Length = length;
            Width = width;
            Weight = weight;
        }

        public override string ToString()
        {
            return $$"""
                    Length: {{Length}}
                    Width: {{Width}}
                    Weight: {{Weight}}
                """;
        }
    }
}
