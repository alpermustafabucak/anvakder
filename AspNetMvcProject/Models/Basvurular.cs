using System.ComponentModel.DataAnnotations;

namespace AspNetMvcProject.Models
{
    public class Basvurular
    {
        [Key]
        public int Id { get; set; }

        // Zorunlu Alanlar
        [Required(ErrorMessage = "Vakfıkebir durumu zorunludur")]
        public VakfikebirDurum VakfikebirDurum { get; set; }

        [Required(ErrorMessage = "Ad zorunludur")]
        [MaxLength(100, ErrorMessage = "Ad en fazla 100 karakter olmalıdır")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad zorunludur")]
        [MaxLength(100, ErrorMessage = "Soyad en fazla 100 karakter olmalıdır")]
        public string Soyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "TC Kimlik No zorunludur")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "TC Kimlik No 11 haneli olmalıdır")]
        [RegularExpression(@"^[0-9]{11}$", ErrorMessage = "TC Kimlik No sadece rakamlardan oluşmalıdır")]
        public string TCKimlik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Doğum tarihi zorunludur")]
        [DataType(DataType.Date)]
        public DateTime DogumTarihi { get; set; }

        [Required(ErrorMessage = "Doğum yeri zorunludur")]
        [MaxLength(100, ErrorMessage = "Doğum yeri en fazla 100 karakter olmalıdır")]
        public string DogumYeri { get; set; } = string.Empty;

        [Required(ErrorMessage = "Cep telefonu zorunludur")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
        [MaxLength(15, ErrorMessage = "Telefon numarası en fazla 15 karakter olmalıdır")]
        public string CepNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Anne adı zorunludur")]
        [MaxLength(100, ErrorMessage = "Anne adı en fazla 100 karakter olmalıdır")]
        public string AnneAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Baba adı zorunludur")]
        [MaxLength(100, ErrorMessage = "Baba adı en fazla 100 karakter olmalıdır")]
        public string BabaAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Taahhütname onayı zorunludur")]
        public bool TaahhutOnay { get; set; }

        [Required(ErrorMessage = "KVKK onayı zorunludur")]
        public bool KVKKOnay { get; set; }

        // İsteğe Bağlı Alanlar
        [MaxLength(200, ErrorMessage = "Üniversite adı en fazla 200 karakter olmalıdır")]
        public string? Universite { get; set; }

        [MaxLength(200, ErrorMessage = "Bölüm adı en fazla 200 karakter olmalıdır")]
        public string? Bolum { get; set; }

        public Sinif? Sinif { get; set; }

        public NotOrtalamaDurum? NotOrtalama { get; set; }

        public SinifTekrarDurum? SinifTekrar { get; set; }

        [MaxLength(100, ErrorMessage = "Baba mesleği en fazla 100 karakter olmalıdır")]
        public string? BabaMeslegi { get; set; }

        [MaxLength(100, ErrorMessage = "Anne mesleği en fazla 100 karakter olmalıdır")]
        public string? AnneMeslegi { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Gelir negatif olamaz")]
        public decimal? AylikToplamGelir { get; set; }

        public EvDurum? EvDurum { get; set; }

        public KardesDurum? UniversitedeOkuyanKardes { get; set; }

        [MaxLength(100, ErrorMessage = "Köy adı en fazla 100 karakter olmalıdır")]
        public string? VakfikebirKoy { get; set; }

        [MaxLength(200, ErrorMessage = "Referans en fazla 200 karakter olmalıdır")]
        public string? DernekYonetimiReferans { get; set; }

        [MaxLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olmalıdır")]
        public string? NedenBursVermeliyiz { get; set; }

        [MaxLength(50, ErrorMessage = "IBAN en fazla 50 karakter olmalıdır")]
        [RegularExpression(@"^TR\d{2}\s?\d{4}\s?\d{4}\s?\d{4}\s?\d{4}\s?\d{4}\s?\d{2}$", ErrorMessage = "Geçerli bir TR IBAN giriniz")]
        public string? IBAN { get; set; }

        // Belge Yolları (Dosya upload için)
        [MaxLength(500)]
        public string? OgrenciBelgesiPath { get; set; }

        [MaxLength(500)]
        public string? NufusKayitOrnegiPath { get; set; }

        [MaxLength(500)]
        public string? TranskriptPath { get; set; }

        [MaxLength(500)]
        public string? GelirBelgesiPath { get; set; }

        [MaxLength(500)]
        public string? IkametgahBelgesiPath { get; set; }

        [MaxLength(500)]
        public string? OzelDurumBelgesiPath { get; set; }

        // Sistem Alanları
        [Required]
        public Guid PublicId { get; set; } = Guid.NewGuid();

        public DateTime BasvuruTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellemeTarihi { get; set; }

        [MaxLength(20)]
        public string BasvuruDurumu { get; set; } = "Beklemede"; // Beklemede, Onaylandı, Reddedildi

        [MaxLength(1000)]
        public string? YoneticiNotu { get; set; }
    }
}