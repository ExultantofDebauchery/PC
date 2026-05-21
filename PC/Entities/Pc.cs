using System.ComponentModel.DataAnnotations;

namespace PC.Entities;

public class Pc
{
    public int Id { get; set; }
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = null!;
    [MaxLength(5)]
    public double Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
    public ICollection<PcComponent> PcComponents { get; set; } = new List<PcComponent>();

}