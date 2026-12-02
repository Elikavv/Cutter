namespace Cutter.Data
{
    public class Detail
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public double Length { get; set; }
        public double Width { get; set; }
        public string? Name { get; set; }
        public int Quantity { get; set; } = 1;
        public bool CanRotate { get; set; } = true;

        // Кромка (например: null = нет, "0.4" = ПВХ 0.4мм, "2.0" = ПВХ 2мм)
        public string? EdgeTop { get; set; }
        public string? EdgeBottom { get; set; }
        public string? EdgeLeft { get; set; }
        public string? EdgeRight { get; set; }
    }
}
