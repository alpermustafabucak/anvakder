using System.ComponentModel.DataAnnotations;

namespace AspNetMvcProject.Models
{
    public class BursBasvuru
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Ad { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        public string Soyad { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        [MaxLength(200)]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(15)]
        public string Telefon { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(200)]
        public string Universite { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(200)]
        public string Bolum { get; set; } = string.Empty;
        
        [Required]
        public int Sinif { get; set; }
        
        [Required]
        [Range(0, 4)]
        public decimal GNO { get; set; }
        
        public DateTime BasvuruTarihi { get; set; } = DateTime.Now;
        
        public bool TaahhutOnay { get; set; }
        
        [MaxLength(500)]
        public string? Notlar { get; set; }
    }
}