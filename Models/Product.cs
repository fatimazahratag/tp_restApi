using System.ComponentModel.DataAnnotations;

namespace tp_restApi.Models
{
    public class Product
    {
        [Required]
        public int? Barcode { get; set; }

        [Required]
        public string Category { get; set; }

        [Required]
        public int? Discount { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public decimal? Price { get; set; }
    }
}
