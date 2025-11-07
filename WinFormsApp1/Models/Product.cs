namespace WinFormsApp1.Models
{
    public class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string[] Sizes { get; set; }

        public string SizesDisplay => Sizes != null ? string.Join(", ", Sizes) : "";
    }
}
