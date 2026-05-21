using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PC.Entities;

public class Component
{
    [Key] [Length(10,10)] public string Code { get; set; } = null!;
    [Required]
    [MaxLength(300)]
    public string Name { get; set; }
    public string? Description{ get; set; }
    public int ComponentManufacturersId { get; set; }
    [ForeignKey(nameof(ComponentManufacturersId))]
    public ComponentManufacturer ComponentManufacturer { get; set; } = null!;
    public int ComponentTypesId { get; set; }
    [ForeignKey(nameof(ComponentTypesId))]
    public ComponentType ComponentType { get; set; } = null!;
    
    public ICollection<PcComponent> PcComponents { get; set; } = new List<PcComponent>();
}