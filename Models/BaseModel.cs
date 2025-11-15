namespace BiletRezervasyonSistemi.Models;

// Tüm modeller için temel sınıf
public abstract class BaseModel
{
    public int Id { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? UpdatedDate { get; set; }
}

