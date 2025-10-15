using System.ComponentModel.DataAnnotations;

namespace Stock_Management_CodeFirst_CRUD.Models
{
    public class Peripheral
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(30,MinimumLength =3)]
        public string Name { get; set; }
        [Required]
        public string Category { get; set; }
        [Required]
        public int QuantityInStock { get; set; }
        [Required]
        [Range(0,1000000)]
        public decimal Price { get; set; }
        [Required]
        [DataType(DataType.Date)]   
        public DateTime AddedDate { get; set; }= DateTime.UtcNow;
    }

}
