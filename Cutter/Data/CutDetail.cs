namespace Cutter.Data
{
    public class CutDetail
    {
        public string? DetailId { get; set; }
        public double Length { get; set; }
        public double Width { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public bool Rotated { get; set; }
        public string? Name { get; set; }
        public int SheetNumber { get; set; }
        public int SheetId { get; set; }
        public string? Id { get; set; }

        // Кромка (например: null = нет, "0.4" = ПВХ 0.4мм, "2.0" = ПВХ 2мм)
        public string? EdgeTop { get; set; }
        public string? EdgeBottom { get; set; }
        public string? EdgeLeft { get; set; }
        public string? EdgeRight { get; set; }
    }
}
