using System.ComponentModel.DataAnnotations;

namespace PC.Entities;

public class ComponentManufacturer
{
    public int Id { get; set; }
    [MaxLength(30)]
    public string Abbreviation { get; set; } = null!;
    [MaxLength(300)]
    public string FullName { get; set; } = null!;
    public DateTime FoundationDate { get; set; }
    public ICollection<Component> Components { get; set; } = new List<Component>();
}